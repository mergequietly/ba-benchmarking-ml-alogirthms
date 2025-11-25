#!/usr/bin/env bash
#SBATCH --job-name=ASCSR_Diabetes
#SBATCH --mem=4G
#SBATCH -o ./result/%x/job.o
#SBATCH -e ./result/%x/job.e
#SBATCH --time=24:00:00
#SBATCH --partition=cpu
#SBATCH --nodes=1
#SBATCH --ntasks=1  
#SBATCH --cpus-per-task=1
#SBATCH -w oc-compute03
srun nix develop --command dotnet run --config cids.settings.json
