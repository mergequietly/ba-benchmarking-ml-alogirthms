#!/usr/bin/env bash
#SBATCH --job-name=sklearn_Pistachio16
#SBATCH --mem=4G
#SBATCH -o job.o
#SBATCH -e job.e
#SBATCH --time=96:00:00
#SBATCH --partition=cpu
#SBATCH --cpus-per-task=2
#SBATCH -w oc-compute03
srun nix develop python run_heros.py -c config.cfg