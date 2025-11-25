import os
import pandas as pd
import sys

from utils.arg_parser import parser_function
from utils.train import compare_models
from utils.class_converter import convert_class_labels
from utils.get_models import load_models_from_config

def run(config):
    datasets_path = config["dataset_path"]
    output_path = config["output_path"]

    for filename in os.listdir(datasets_path):
        if filename.lower().endswith(".csv"):
            dataset_name = str.split(filename, ".")[0]
            file_path = os.path.join(datasets_path, filename)
            file_name = os.path.splitext(os.path.basename(dataset_name))[0]
            output_path = output_path + '/' + file_name
            if not os.path.exists(output_path):
                os.makedirs(output_path)
            output_file_name = os.path.join(output_path, config["experiment_name"])
            df = pd.read_csv(file_path, sep=",")
            #df = df.drop(columns=["Id"], axis=1)
            df = convert_class_labels(df, config["class_label"])
            X = df.drop(config["outcome_label"], axis=1)
            y = df[config["outcome_label"]].values
            print(pd.value_counts(y))
            models = load_models_from_config(config, X, df)
            compare_models(X, y, models, output_file_name)
    return 0

if __name__ == '__main__':
    config_dict = parser_function(sys.argv)
    sys.exit(run(config_dict))

