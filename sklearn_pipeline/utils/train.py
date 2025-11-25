from sklearn.model_selection import StratifiedKFold, cross_validate
from sklearn.metrics import make_scorer, accuracy_score, f1_score, precision_score, recall_score
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import StandardScaler
import numpy as np
import pandas as pd
from tqdm import tqdm
from gplearn.genetic import SymbolicClassifier as GP
import pickle
from utils.get_models import HEROSWrapper

def compare_models(X, y, models: dict, output_path):
    """
    Compare multiple scikit-learn compatible models on a multiclass classification problem
    using stratified 10-fold cross validation.

    Parameters:
    -----------
    X : array-like, shape (n_samples, n_features)
        Input features.
    y : array-like, shape (n_samples,)
        Target labels.
    models : dict
        Dictionary of {model_name: metrics{metrics: score}}.

    Returns:
    --------
    results_df : pd.DataFrame
        DataFrame with mean and std for Accuracy, Macro F1, Macro Precision, Macro Recall.
    """

    scorers = {
        "accuracy": make_scorer(accuracy_score),
        "f1_macro": make_scorer(f1_score, average="macro"),
        "precision_macro": make_scorer(precision_score, average="macro"),
        "recall_macro": make_scorer(recall_score, average="macro")
    }

    cv = StratifiedKFold(n_splits=2, shuffle=True, random_state=42)

    results = {}

    for name, model in tqdm(models.items(), desc="Evaluating models"):
        print(f'Currently training: {name}')
        steps = []
        if not isinstance(model, GP):
            steps.append(("scaler", StandardScaler()))
        steps.append(("clf", model))
        pipeline = Pipeline(steps)
        cv_results = cross_validate(
            pipeline, X, y,
            cv=cv,
            scoring=scorers,
            return_train_score=False,
            error_score="raise"
        )
        
        #deprecated code used for HEROS model saving
        if type(model) == type(HEROSWrapper):
            with open(output_path + '/heros.pickle', 'wb') as f:
                pickle.dump(model, f)
            rule_tracking_df = model.get_performance_tracking()
            rule_tracking_df.to_csv(output_path + '/rule_pop_tracking.csv', index=False)

        results[name] = {
            metric: f"{np.average(cv_results[f'test_{metric}']):.3f}"
            for metric in scorers.keys()
        }

    results_df = pd.DataFrame(results).T
    results_df.to_csv(f'{output_path}.csv')
    print(results_df)
    return results_df
