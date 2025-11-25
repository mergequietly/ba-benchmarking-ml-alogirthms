import pandas as pd
import os
from skrebate import MultiSURF, TURF

def balanced_sampling(df, outcome_label, max_instances):
    """
    Returns a dataframe with a sampled number of rows from the original (retaining class balance if possible).
    Works for multi-class classification.
    """
    classes = df[outcome_label].unique()
    n_classes = len(classes)

    # Determine number of rows to sample per class
    n_per_class = max_instances // n_classes
    sampled_list = []

    for c in classes:
        df_class = df[df[outcome_label] == c]
        n_class = min(n_per_class, len(df_class))
        sampled_list.append(df_class.sample(n=n_class, replace=False))

    # Concatenate and shuffle
    sampled_df = pd.concat(sampled_list).sample(frac=1).reset_index(drop=True)
    return sampled_df


def knowlege_gen(train_df, X, outcome_label, max_instances,
                 excluded_column, instanceID_label,
                 use_turf, output_path, turf_pct, feature_names):

    fs_train_df = balanced_sampling(train_df, outcome_label, max_instances)

    # Drop unwanted columns
    try:
        fs_X = fs_train_df.drop(excluded_column, axis=1)
    except:
        fs_X = fs_train_df
        print('Excluded column not available')

    try:
        fs_X = fs_X.drop(instanceID_label, axis=1)
    except:
        print('Instance ID column not available')

    fs_X = fs_X.drop(outcome_label, axis=1)

    # Finalize X and y
    fs_X = fs_X.values
    fs_y = fs_train_df[outcome_label].values

    # Optional TURF Parameters
    num_scores_to_return = int(X.shape[1] / 2.0)

    # Output path for scores
    if use_turf:
        score_path_name = os.path.join(output_path, 'MultiSURF_TuRF_Scores.csv')
    else:
        score_path_name = os.path.join(output_path, 'MultiSURF_Scores.csv')

    # Compute or load feature importance
    if not os.path.isfile(score_path_name):
        if use_turf:
            print("Generating MultiSURF/TuRF Scores:")
            clf = TURF(MultiSURF(n_jobs=None),
                       pct=turf_pct,
                       num_scores_to_return=num_scores_to_return).fit(fs_X, fs_y)
        else:
            print("Generating MultiSURF Scores:")
            clf = MultiSURF(n_jobs=None).fit(fs_X, fs_y)

        ek = clf.feature_importances_
        score_data = pd.DataFrame({'Feature': feature_names, 'Score': ek})
        score_data.to_csv(score_path_name, index=False)
    else:
        print("Loading MultiSURF Scores")
        loaded_data = pd.read_csv(score_path_name)
        ek = loaded_data['Score'].tolist()

    return ek
