#!/usr/bin/env bash
#SBATCH --job-name=sklearn_MNIST_small
#SBATCH --mem=8G
#SBATCH -o job.o
#SBATCH -e job.e
#SBATCH --time=96:00:00
#SBATCH --partition=cpu
#SBATCH --cpus-per-task=2
#SBATCH -w oc-compute03
srun nix develop python run.py -c config.cfg