# CIDS Command Line

The [CIDS](https://github.com/2425444589/CIDS) tool has been updated with a rudimentary command-line option that allows the user to select datasets, specify output paths for results, and run multiple independent experiments using the `cids.settings.json`. The metrics have also been expended to include F1-Score, Marco Precision and Macro Recall.

## Usage

```bash
dotnet run --config <path/to/cids.config.jason>
```

### Config Arguments

- **dataset** (required): ConfigGroupe name of the dataset to test
- **output_path** (optional): Directory to save results. If not specified, results will be saved to `./result/`
- **csvPath** (required): Path to the dataset
- **num_runs** (optional): Number of independent runs to perform. If not specified, defaults to 1 (single 10-fold cross-validation)
- **csvLabelColumn** (required): The label column in the provided dataset
- **preferConfig** (required): keep True to use the config file (Highly recommended) (only included to escape old CLI logic)

### Combined Report Contents

The combined report includes:

- **Summary Statistics**: Mean and standard deviation for accuracy, macro precision, macro recall, and macro F1-score
- **Individual Run Results**: Tabulated results for each independent run
- **Detailed Fold Results**: Complete breakdown of all 10 folds for each run
- **Performance Analysis**: Best and worst run identification, total execution time

### Output Structure

For multiple runs, the output structure will be:

```
output_path/
├── Run_01/
│   ├── [timestamp]_dataset0.txt
│   ├── [timestamp]_dataset1.txt
│   └── ...
├── Run_02/
│   ├── [timestamp]_dataset0.txt
│   ├── [timestamp]_dataset1.txt
│   └── ...
├── ...
├── Run_30/
│   ├── [timestamp]_dataset0.txt
│   ├── [timestamp]_dataset1.txt
│   └── ...
├── Combined_Report_dataset_YYYYMMDD_HHMMSS.txt
└── Combined_Report_dataset_YYYYMMDD_HHMMSS.json
```

## Available Dataset Configs

| Config Name       | Description               |
| ----------------- | ------------------------- |
| `pumpkingseed`    | Pumpkin Seed dataset      |
| `whitewine`       | White Wine Binary dataset |
| `efifull`         | EFI Full dataset          |
| `drybean`         | Dry Bean dataset          |
| `pistachio16`     | Pistachio 16 dataset      |
| `pistachio28`     | Pistachio 28 dataset      |
| `raisin`          | Raisin dataset            |
| `ricecammeo`      | Rice Cammeo dataset       |
| `pulsar`          | Pulsar dataset            |
| `pulsarimbalance` | Pulsar Imbalanced dataset |
| `fruit`           | Fruit dataset             |
| `face`            | Face dataset              |
| `stress`          | Stress dataset            |
| `iris`            | Iris dataset              |
| `diabete`         | Diabete dataset           |
| `minist`          | MINIST dataset            |
| `mspet`           | MSPET dataset             |
| `fminist`         | FMINIST dataset           |
| `ginger`          | Ginger dataset            |
| `htru`            | HTRU2 dataset             |
| `mushroom`        | UCI mushroom dataset      |
| `cancer`          | UCI breast cancer         |
| `wine`            | UCI Wine quality          |

## Building and Running

1. Build the project using your preferred method (dotnet CLI, etc.)
2. Navigate to the projects root directory containing `CIDS.csproj`
3. Run the command-line interface as described above

## Running on a Cluster

If your compute cluster is hosted via NixOS, managed with SLURM and supports NixOS Flakes, simply adjust the `run.sbatch` file to the specifications of your cluster and run the command below.

```bash
sbatch run.sbatch
```
