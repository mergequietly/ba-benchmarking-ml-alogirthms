import pandas as pd


def convert_class_labels(df, class_label):
    df[class_label] = pd.factorize(df[class_label])[0]
    return df
