import os
import pandas as pd
import sys

from utils.arg_parser import parser_function
from utils.train import compare_models
from utils.class_converter import convert_class_labels
from utils.get_models import load_models_from_config
from heros_training import train_heros


def run(config):
    datasets_path = config["dataset_path"]

    for filename in os.listdir(datasets_path):
        if not filename.lower().endswith(".csv"):
            continue

        dataset_name = os.path.splitext(filename)[0]
        file_path = os.path.join(datasets_path, filename)
        output_path = os.path.join(config["output_path"], dataset_name)
        if not os.path.exists(output_path):
            os.makedirs(output_path)

        print(f"\n=== Processing dataset: {dataset_name} ===")
        df = pd.read_csv(file_path)
        df = convert_class_labels(df, config["class_label"])
        X = df.drop(config["outcome_label"], axis=1).values
        y = df[config["outcome_label"]].values

        train_heros(X, y, output_path)

    print("\nAll datasets processed successfully.")
    return 0

if __name__ == "__main__":
    config_dict = parser_function(sys.argv)
    sys.exit(run(config_dict))