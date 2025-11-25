import os
import numpy as np
import pandas as pd
from sklearn.model_selection import StratifiedKFold
from sklearn.metrics import classification_report, accuracy_score, f1_score, precision_score, recall_score
from skheros.heros import HEROS
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import StandardScaler

def train_heros(X, y, output_path, n_splits=2, random_state=42, iterations=200000, pop_size=5000, model_iterations=150,
                model_pop_size=1500):
  
    cat_feat_indexes = list(range(X.shape[1]))
    kf = StratifiedKFold(n_splits=n_splits, shuffle=True, random_state=random_state)
    feature_scaler = Pipeline([
        ("Scaler", StandardScaler())
    ])
    feature_scaler.fit(X)
    X = feature_scaler.transform(X)

    all_reports, all_acc, all_f1, all_pre, all_rec = [], [], [], [], []
    
    if not os.path.exists(output_path):
        os.makedirs(output_path)

    for fold, (train_index, test_index) in enumerate(kf.split(X, y), start=1):
        print(f"\n===== Fold {fold} =====")

        X_train, X_test = X[train_index], X[test_index]
        y_train, y_test = y[train_index], y[test_index]

        heros = HEROS(
            iterations=iterations,
            pop_size=pop_size,
            nu=1,
            model_iterations=model_iterations,
            model_pop_size=model_pop_size,
            random_state=random_state,
        )

        heros.fit(X_train, y_train, cat_feat_indexes=cat_feat_indexes)


        best_model_index = heros.auto_select_top_model(X_test, y_test, verbose=True)
        predictions = heros.predict(X_test, target_model=best_model_index)

        report = classification_report(y_test, predictions, digits=4, output_dict=True)
        acc = accuracy_score(y_test, predictions)
        f1 = f1_score(y_test, predictions, average='macro')
        precision = precision_score(y_test, predictions, average='macro')
        recall = recall_score(y_test, predictions, average='macro')

        print(f"Fold {fold} - Accuracy: {acc:.4f}, Macro F1: {f1:.4f}")
        print(classification_report(y_test, predictions, digits=4))


        all_reports.append(report)
        all_acc.append(acc)
        all_f1.append(f1)
        all_pre.append(precision)
        all_rec.append(recall)


    metrics_summary = {
        "accuracy": np.average(all_acc),
        "f1_macro": np.average(all_f1),
        "precision_macro": np.average(all_pre),
        "recall_macro": np.average(all_rec)
     }


    metrics_file = os.path.join(output_path, "metrics_summary.csv")
    pd.DataFrame([metrics_summary]).to_csv(metrics_file, index=False)


    reports_file = os.path.join(output_path, "fold_reports.npy")
    np.save(reports_file, all_reports)

    print(f"\nTraining complete. Summary metrics saved to: {metrics_file}")
    return metrics_summary