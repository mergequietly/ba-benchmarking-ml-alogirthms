This part of the repository represents the sci-kit learn pipeline used to train models on the multiclass classification problems

## Config Arguments
Adjust the `config.cfg` arguments according to your needs


- **dataset_path**: Path to the dataset
- **output_path**: Path where results should be saved
- **experiment_name**: Name of test (also used as the save name for the results)
- **class_label**: Name of the label column in the provided dataset
- **instance_label**: Name of the ID column in the provided dataset or `None`
- **excluded_column**: Columns that should be excluded from the dataset or `None`
- **treat_features_as**: Either a list of quantitive feature columns or `'categorical'`
- **instanceID_label**: Keep same as `instance_label`
- **outcome_label**: Keep same as `class_label`
- **max_instances**: Maximum instances of the multi serve for the expert knowledge (Currently no ek is used) 
- **models**: Models to be included in the training, must be element of `['LogisticRegression', 'DT', 'NB', 'RandomForest', 'GP', 'XGB', 'ANN', 'SVC', 'XCS', 'ExSTraCS']` (ignored for run_heros.py | heros.sbatch)

## Run Locally
- Install Python (tested on Python 3.11)
- Install the requirements listed in `requirements.txt`
- Run the command bellow

```bash
Python run.py -c config.cfg
```

## To run on the Cluster
- make sure your cluster runs NixOS
- make sure your cluster supports NixOS Flakes
- Run the command bellow

For all models except HEROS:
```bash
sbatch run.sbatch
```

For HEROS:
```bash
sbatch heros.sbatch
```