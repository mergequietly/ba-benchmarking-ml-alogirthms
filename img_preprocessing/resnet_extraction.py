import os
import pandas
import torch
import torch.nn as nn
import torch.optim as optim
from torch.utils.data import DataLoader, random_split
from torchvision import datasets, transforms, models
import pandas as pd
import glob
from tqdm import tqdm
from sklearn.preprocessing import RobustScaler, MinMaxScaler, StandardScaler
from sklearn.pipeline import Pipeline
import matplotlib.pyplot as plt


# Feature Extractor
class ResNet101FeatureExtractor(nn.Module):
    def __init__(self, output_dim=64, pretrained=True, freeze_backbone=True):
        super().__init__()
        resnet101 = models.resnet101(pretrained=pretrained)
        self.backbone = nn.Sequential(*list(resnet101.children())[:-1])

        if freeze_backbone:
            for param in self.backbone.parameters():
                param.requires_grad = False

        self.fc = nn.Sequential(
            nn.Linear(2048, 1024),
            nn.LeakyReLU(inplace=True),
            nn.Linear(1024, output_dim)
        )

    def forward(self, x):
        # Expand grayscale images
        x = x.repeat(1, 3, 1, 1)
        x = nn.functional.interpolate(x, size=(224, 224), mode="bilinear", align_corners=False)
        feats = self.backbone(x) 
        feats = feats.view(feats.size(0), -1)
        out = self.fc(feats)  # [batch, feature_dim]
        return out


class ResNet50FeatureExtractor(nn.Module):
    def __init__(self, output_dim=64, pretrained=True, freeze_backbone=True):
        super().__init__()
        resnet50 = models.resnet50(pretrained=pretrained)
        self.backbone = nn.Sequential(*list(resnet50.children())[:-1])

        if freeze_backbone:
            for param in self.backbone.parameters():
                param.requires_grad = False

        self.fc = nn.Sequential(
            nn.Linear(2048, 1024),
            nn.LeakyReLU(inplace=True),
            nn.Linear(1024, output_dim)
        )

    def forward(self, x):
        # Expand grayscale images
        x = x.repeat(1, 3, 1, 1)
        x = nn.functional.interpolate(x, size=(224, 224), mode="bilinear", align_corners=False)
        feats = self.backbone(x) 
        feats = feats.view(feats.size(0), -1)
        out = self.fc(feats)  # [batch, feature_dim]
        return out

class MNISTResNet101(nn.Module):
    def __init__(self, feature_dim=64, pretrained=True, freeze_backbone=True):
        super().__init__()
        self.feature_extractor = ResNet101FeatureExtractor(
            output_dim=feature_dim,
            pretrained=pretrained,
            freeze_backbone=freeze_backbone
        )
        self.classifier = nn.Linear(feature_dim, 10)

    def forward(self, x):
        features = self.feature_extractor(x)
        logits = self.classifier(features)
        return logits, features
    
class MNISTResNet50(nn.Module):
    def __init__(self, feature_dim=64, pretrained=True, freeze_backbone=True):
        super().__init__()
        self.feature_extractor = ResNet50FeatureExtractor(
            output_dim=feature_dim,
            pretrained=pretrained,
            freeze_backbone=freeze_backbone
        )
        self.classifier = nn.Linear(feature_dim, 10)

    def forward(self, x):
        features = self.feature_extractor(x)
        logits = self.classifier(features)
        return logits, features


def validate(model, val_loader, device, criterion):
    """Evaluates the model on validation set"""
    model.eval()
    total_loss = 0
    correct = 0
    total = 0

    with torch.no_grad():
        for imgs, labels in val_loader:
            imgs, labels = imgs.to(device), labels.to(device)
            logits, _ = model(imgs)
            loss = criterion(logits, labels)

            total_loss += loss.item()
            _, predicted = torch.max(logits.data, 1)
            total += labels.size(0)
            correct += (predicted == labels).sum().item()

    avg_loss = total_loss / len(val_loader)
    accuracy = 100 * correct / total
    return avg_loss, accuracy


def plot_training_history(train_losses, val_losses, val_accuracies):
    """Visualize training progress"""
    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(14, 5))

    epochs = range(1, len(train_losses) + 1)

    ax1.plot(epochs, train_losses, 'b-', label='Train Loss')
    ax1.plot(epochs, val_losses, 'r-', label='Val Loss')
    ax1.set_xlabel('Epoch')
    ax1.set_ylabel('Loss')
    ax1.set_title('Training and Validation Loss')
    ax1.legend()
    ax1.grid(True)

    ax2.plot(epochs, val_accuracies, 'g-', label='Val Accuracy')
    ax2.set_xlabel('Epoch')
    ax2.set_ylabel('Accuracy (%)')
    ax2.set_title('Validation Accuracy')
    ax2.legend()
    ax2.grid(True)

    plt.tight_layout()
    plt.savefig('./training_history2.png', dpi=100)
    print("Training history saved to ./training_history2.png")


# Training
def train_or_load_model(weights_path="fmnist_resnet101_5.pth", freeze_backbone=True,
                        epochs=5, batch_size=32, lr=1e-3, val_split=0.2, patience=5, dataset=None):
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    print(f'Using {device}')
    model = MNISTResNet101(feature_dim=64, pretrained=True, freeze_backbone=freeze_backbone).to(device)

    if os.path.exists(weights_path) and epochs < 1:
        print(f"Loading pre-trained model with weights from {weights_path}...")
        model.load_state_dict(torch.load(weights_path, map_location=device))
        return model
    elif os.path.exists(weights_path) and epochs >= 1:
        print(f"Loading pre-trained weights from {weights_path}...")
        model.load_state_dict(torch.load(weights_path, map_location=device))


    print("Training model from scratch...")

    # get Dataset & dataloader
    transform = transforms.ToTensor()
    if dataset is None:
        full_dataset = datasets.FashionMNIST(root="./data", train=True, transform=transform, download=True)

    train_size = int((1 - val_split) * len(full_dataset))
    val_size = len(full_dataset) - train_size
    train_set, val_set = random_split(full_dataset, [train_size, val_size])

    train_loader = DataLoader(train_set, batch_size=batch_size, shuffle=True)
    val_loader = DataLoader(val_set, batch_size=batch_size, shuffle=False)

    optimizer = optim.AdamW(model.parameters(), lr=lr)
    criterion = nn.CrossEntropyLoss()                          
    scheduler = torch.optim.lr_scheduler.CosineAnnealingWarmRestarts(optimizer, T_0=10, T_mult=2)

    # Train loop
    model.train()
    best_val_loss = float('inf')
    patience_counter = 0

    train_losses = []
    val_losses = []
    val_accuracies = []

    for epoch in range(epochs):
        total_loss = 0
        pbar = tqdm(train_loader, desc=f"Epoch {epoch + 1}/{epochs}", unit="batch")

        for imgs, labels in pbar:
            imgs, labels = imgs.to(device), labels.to(device)

            logits, _ = model(imgs)
            loss = criterion(logits, labels)

            optimizer.zero_grad()
            loss.backward()
            optimizer.step()
            total_loss += loss.item()

            pbar.set_postfix({"loss": f"{loss.item():.4f}"})

        avg_train_loss = total_loss / len(train_loader)
        train_losses.append(avg_train_loss)

        # Validation
        val_loss, val_acc = validate(model, val_loader, device, criterion)
        val_losses.append(val_loss)
        val_accuracies.append(val_acc)

        print(f"Epoch {epoch + 1}/{epochs} - Train Loss: {avg_train_loss:.4f} | "
              f"Val Loss: {val_loss:.4f} | Val Acc: {val_acc:.2f}%")

        if val_loss < best_val_loss:
            best_val_loss = val_loss
            patience_counter = 0
            # Save best model
            torch.save(model.state_dict(), weights_path)
            print(f"  → Model improved! Saved to {weights_path}")
        else:
            patience_counter += 1
            print(f"  → No improvement ({patience_counter}/{patience})")
            if patience_counter >= patience:
                print(f"Early stopping triggered after {epoch + 1} epochs")
                break

        scheduler.step(val_loss)
        model.train()

    print(f"Training complete. Best model saved to {weights_path}")

    # Plot history
    plot_training_history(train_losses, val_losses, val_accuracies)

    return model

# Extract Features
def extract_features_dataset(weights_path="fmnist_resnet101_5.pth", batch_size=32,
                             output_csv="./datasets/new_fmnist.csv", dataset=None):
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")

    print("loading data...")
    transform = transforms.ToTensor()
    if dataset is None:
        dataset = datasets.FashionMNIST(root="./data", train=True, transform=transform, download=True)
    loader = DataLoader(dataset, batch_size=batch_size, shuffle=False)

    print("loading model...")
    model = MNISTResNet101(feature_dim=64, pretrained=True, freeze_backbone=True).to(device)
    model.load_state_dict(torch.load(weights_path, map_location=device))
    model.eval()

    all_features = []
    all_labels = []

    pbar = tqdm(loader, desc=f"Extracting features from the dataset", unit="batch")

    print("starting feature extraction")
    with torch.no_grad():
        for imgs, labels in pbar:
            imgs = imgs.to(device)
            _, features = model(imgs)
            all_features.append(features.cpu())
            all_labels.append(labels)

    features = torch.cat(all_features).numpy()
    labels = torch.cat(all_labels).numpy()

    print("saving results")
    df = pd.DataFrame(features, columns=[f"feat_{i}" for i in range(features.shape[1])])
    df["Class"] = labels
    df.to_csv(output_csv, index=False)
    print(f"Feature dataset saved to {output_csv}")
    print("Done!")
    return df

def extract_features_dataset_resnet50(weights_path="fmnist_resnet101_5.pth", batch_size=32,
                             output_csv="./datasets/new_fmnist.csv", dataset=None):
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")

    print("loading data...")
    transform = transforms.ToTensor()
    if dataset is None:
        dataset = datasets.FashionMNIST(root="./data", train=True, transform=transform, download=True)
    loader = DataLoader(dataset, batch_size=batch_size, shuffle=False)

    print("loading model...")
    model = MNISTResNet50(feature_dim=64, pretrained=True, freeze_backbone=True).to(device)
    model.load_state_dict(torch.load(weights_path, map_location=device))
    model.eval()

    all_features = []
    all_labels = []

    pbar = tqdm(loader, desc=f"Extracting features from the dataset", unit="batch")

    print("starting feature extraction")
    with torch.no_grad():
        for imgs, labels in pbar:
            imgs = imgs.to(device)
            _, features = model(imgs)
            all_features.append(features.cpu())
            all_labels.append(labels)

    features = torch.cat(all_features).numpy()
    labels = torch.cat(all_labels).numpy()

    print("saving results")
    df = pd.DataFrame(features, columns=[f"feat_{i}" for i in range(features.shape[1])])
    df["Class"] = labels
    df.to_csv(output_csv, index=False)
    print(f"Feature dataset saved to {output_csv}")
    print("Done!")
    return df


# used to scale dataset features for the ASCSR+ model
def scale_df(df_path, output_path):
    feature_scaler = Pipeline([
        ("standard", StandardScaler())
    ])
    df = pandas.read_csv(df_path)
    feature_df = df.drop(columns="Class", axis=1)
    scaled_df = pd.DataFrame(
        feature_scaler.fit_transform(feature_df),
        columns=df.columns[:-1]
    )
    scaled_df["Class"] = df["Class"]
    scaled_df = scaled_df.round(6)
    scaled_df.to_csv(output_path, index=False)


# example usage
train_or_load_model(epochs=3, freeze_backbone=False, lr=1e-5, patience=2)
train_or_load_model(epochs=10, freeze_backbone=True, lr=1e-4, patience=5)
extract_features_dataset_resnet50(output_csv="./datasets/new_trained_FMNIST.csv")

