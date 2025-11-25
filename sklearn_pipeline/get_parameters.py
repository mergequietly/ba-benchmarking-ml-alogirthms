import pickle

# Load the model from file
with open("model.pkl", "rb") as f:
    model = pickle.load(f)

# If it's a scikit-learn estimator, you can get all hyperparameters:
if hasattr(model, "get_params"):
    params = model.get_params()
    for key, value in params.items():
        print(f"{key}: {value}")
else:
    print("This model does not support get_params(). Type:", type(model))
