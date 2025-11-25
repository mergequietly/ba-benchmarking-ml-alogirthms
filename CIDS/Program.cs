using CIDS.Config;
using CIDS.DSCI;
using CIDS.DSCI.Support;
using CIDS.Environment;
using CIDS.Reporting;
using CIDS.RuleIdentifiedNeuron;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CIDS
{
    class Program
    {
        static void Main(string[] args)
        {
            var options = LoadOptions(args);
            string outputPath = string.IsNullOrEmpty(options.OutputPath) ? null : options.OutputPath;
            int numRuns = options.NumRuns;

            // Check if this is a single CSV file request
            if (string.IsNullOrWhiteSpace(options.Dataset))
            {
                ShowUsage();
                return;
            }

            string dataset = options.Dataset.ToLower();
            if (!IsValidDataset(dataset))
            {
                Console.WriteLine($"Error: Invalid dataset '{dataset}'");
                ShowAvailableDatasets();
                return;
            }

            if (string.IsNullOrEmpty(outputPath))
            {
                outputPath = @System.Environment.CurrentDirectory + @"\result\";
            }

            if (!string.IsNullOrWhiteSpace(options.CsvPath))
            {
                string csvPath = options.CsvPath;
                if (System.IO.File.Exists(csvPath))
                {
                    string datasetName = options.Dataset.ToLower();
                    SingleCSVTrain(csvPath, datasetName, outputPath, numRuns);
                    return;
                }
                else
                {
                    Console.WriteLine($"Error: CSV file not found: {csvPath}");
                    return;
                }
            }
            if (string.IsNullOrWhiteSpace(options.CsvPath))
            {
            if (numRuns == 1)
            {
                TenFoldTrain(dataset, outputPath);
            }
            else
            {
                MultipleRunsTrain(dataset, outputPath, numRuns);
            }
            }
        }

        static void ShowUsage()
        {
            Console.WriteLine("CIDS - Command Line Interface");
            Console.WriteLine("Usage: CIDS.exe <dataset> [output_path] [num_runs] | --config <path>");
            Console.WriteLine();
            Console.WriteLine("Arguments:");
            Console.WriteLine("dataset      - Name of the dataset to test OR csv:path/to/file.csv");
            Console.WriteLine("output_path  - Directory to save results (optional)");
            Console.WriteLine("num_runs     - Number of independent runs (default: 1)");
            Console.WriteLine("--config     - Path to JSON config file (defaults to cids.settings.json if present)");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("CIDS.exe minist                  - Single 10-fold run");
            Console.WriteLine("CIDS.exe minist C:\\Results\\ 30 - 30 independent runs");
            Console.WriteLine("CIDS.exe csv:data.csv           - Use single CSV file with auto-splitting");
            Console.WriteLine("CIDS.exe csv:data.csv C:\\Results\\ 5 - Single CSV with 5 runs");
            Console.WriteLine("CIDS.exe --config cids.settings.json  - Use settings file");
            Console.WriteLine();
            ShowAvailableDatasets();
        }

        static void ShowAvailableDatasets()
        {
            Console.WriteLine("Available datasets:");
            Console.WriteLine("  pumpkingseed    - Pumpkin Seed dataset");
            Console.WriteLine("  whitewine       - White Wine Binary dataset");
            Console.WriteLine("  efifull         - EFI Full dataset");
            Console.WriteLine("  drybean         - Dry Bean dataset");
            Console.WriteLine("  pistachio16     - Pistachio 16 dataset");
            Console.WriteLine("  pistachio28     - Pistachio 28 dataset");
            Console.WriteLine("  raisin          - Raisin dataset");
            Console.WriteLine("  ricecammeo      - Rice Cammeo dataset");
            Console.WriteLine("  pulsar          - Pulsar dataset");
            Console.WriteLine("  pulsarimbalance - Pulsar Imbalanced dataset");
            Console.WriteLine("  fruit           - Fruit dataset");
            Console.WriteLine("  face            - Face dataset");
            Console.WriteLine("  stress          - Stress dataset");
            Console.WriteLine("  iris            - Iris dataset");
            Console.WriteLine("  diabete         - Diabete dataset");
            Console.WriteLine("  minist          - MINIST dataset");
            Console.WriteLine("  mspet           - MSPET dataset");
            Console.WriteLine("  fminist         - FMINIST dataset");
            Console.WriteLine("  ginger          - Ginger dataset");
        }

        static bool IsValidDataset(string dataset)
        {
            var validDatasets = new[] {
                "pumpkingseed", "whitewine", "efifull", "drybean", "pistachio16", "pistachio28",
                "raisin", "ricecammeo", "pulsar", "pulsarimbalance", "fruit", "face", "stress",
                "iris", "diabete", "minist", "mspet", "fminist", "ginger", "htru2", "mushroom", "cancer"
            };
            return validDatasets.Contains(dataset);
        }

        static (InterfaceEnv env, InterfaceConfig config) GetDatasetConfig(string dataset)
        {
            return dataset switch
            {
                "pumpkingseed" => (new EnvPumpkingSeed(), new ConfigPumpkingSeed()),
                "whitewine" => (new EnvWhiteWineBinary(), new ConfigWhiteWineBinary()),
                "efifull" => (new EnvEFIfull(), new ConfigEFIfull()),
                "drybean" => (new EnvDryBean(), new ConfigDryBean()),
                "pistachio16" => (new EnvPistachio16(), new ConfigPistachio16()),
                "pistachio28" => (new EnvPistachio28(), new ConfigPistachio28()),
                "raisin" => (new EnvRaisin(), new ConfigRaisin()),
                "ricecammeo" => (new EnvRiceCammeo(), new ConfigRiceCammeo()),
                "pulsar" => (new EnvPulsar(), new ConfigPulsar()),
                "pulsarimbalance" => (new EnvPulsarImbalance(), new ConfigPulsarImbalanced()),
                "fruit" => (new EnvFruit(), new ConfigFruit()),
                "face" => (new EnvFace(), new ConfigFace()),
                "stress" => (new EnvStress(), new ConfigStress()),
                "iris" => (new EnvIris(), new ConfigIris()),
                "diabete" => (new EnvDiabete(), new ConfigDiabete()),
                "minist" => (new EnvMINIST(), new ConfigMINIST()),
                "mspet" => (new EnvMSPET(), new ConfigMSPET()),
                "fminist" => (new EnvFMINIST(), new ConfigFMINIST()),
                "ginger" => (new EnvGinger(), new ConfigGinger()),
                _ => throw new ArgumentException($"Unknown dataset: {dataset}")
            };
        }

        static InterfaceConfig GetConfig(string dataset)
        {
            return dataset switch
            {
                "pumpkingseed" => new ConfigPumpkingSeed(),
                "whitewine" => new ConfigWhiteWineBinary(),
                "efifull" => new ConfigEFIfull(),
                "drybean" => new ConfigDryBean(),
                "pistachio16" => new ConfigPistachio16(),
                "pistachio28" => new ConfigPistachio28(),
                "raisin" => new ConfigRaisin(),
                "ricecammeo" => new ConfigRiceCammeo(),
                "pulsar" => new ConfigPulsar(),
                "pulsarimbalance" => new ConfigPulsarImbalanced(),
                "fruit" => new ConfigFruit(),
                "face" => new ConfigFace(),
                "stress" => new ConfigStress(),
                "iris" => new ConfigIris(),
                "diabete" => new ConfigDiabete(),
                "minist" => new ConfigMINIST(),
                "mspet" => new ConfigMSPET(),
                "fminist" => new ConfigFMINIST(),
                "ginger" => new ConfigGinger(),
                "htru2" => new ConfigHTRU2(),
                "mushroom" => new ConfigMushroom(),
                "cancer" => new ConfigBreastCancer(),
                _ => throw new ArgumentException($"Unknown dataset: {dataset}")
            };
        }

        static void TenFoldTrain(string dataset, string outputPath)
        {
            var (sample, settings) = GetDatasetConfig(dataset);

            Console.WriteLine($"Starting 10-fold cross-validation for dataset: {dataset}");
            Console.WriteLine($"Results will be saved to: {outputPath}");

            double sumAccuracy = 0;
            ArrayList accuracys = new ArrayList();
            var foldResults = new List<JsonFoldResult>();
            SupportTextManipulate supportSave = new SupportTextManipulate(outputPath);

            foreach (int _id in Enumerable.Range(0, 10))
            {
                Console.WriteLine($"Processing fold: {_id}");
                if (sample.GetEnv(_id, out EnvStruct.Environment _train, out EnvStruct.Environment _test))
                {
                    settings.GetConfig(out ConfigTrain tconfig);
                    ASCSEnter ascs = new ASCSEnter();
                    //ascs.Train(ref _train, ref tconfig, out Dictionary<string, Queue<RuleNeuron>> Model);
                    //double testAccuracy = ascs.Test(ref Model, ref _test);
                    ascs.TrainPlus(ref _train, ref tconfig, out Dictionary<string, Queue<RuleNeuron>> Model, ref _test);
                    Dictionary<string, double> precision, recall, f1;
                    double macroPrecision, macroRecall, macroF1;
                    double testAccuracy = CIDS.DSCI.Prediction.PredictionWithEvaluateRules.PredictTest(
                        ref Model, ref _test, out int _unMatch, out int _conflictNum,
                        out precision, out recall, out f1, out macroPrecision, out macroRecall, out macroF1);

                    var (ruleCount, avgConditionLength) = AnalyzeModel(Model);

                    accuracys.Add(testAccuracy);
                    sumAccuracy += testAccuracy;

                    // Create JSON fold result
                    var jsonFoldResult = new JsonFoldResult
                    {
                        FoldNumber = _id + 1,
                        Accuracy = testAccuracy,
                        MacroPrecision = macroPrecision,
                        MacroRecall = macroRecall,
                        MacroF1 = macroF1,
                        UncoveredInstances = _unMatch,
                        ConflictingInstances = _conflictNum,
                        Precision = new Dictionary<string, double>(precision),
                        Recall = new Dictionary<string, double>(recall),
                        F1 = new Dictionary<string, double>(f1),
                        RuleCount = ruleCount,
                        AverageConditionLength = avgConditionLength
                    };
                    foldResults.Add(jsonFoldResult);

                    Console.WriteLine($"Fold {_id} completed with accuracy: {testAccuracy:F4}, rules: {ruleCount}, avg condition length: {avgConditionLength:F2}");
                    Console.WriteLine(supportSave.SupportSave(ref Model, ref testAccuracy, ref _unMatch, ref _conflictNum, ref precision, ref recall, ref f1, ref macroPrecision, ref macroRecall, ref macroF1, ref sample, _id));
                }
            }

            // Generate JSON report for single run
            var jsonReport = new JsonReport
            {
                Dataset = dataset,
                Generated = DateTime.Now,
                TotalRuns = 1,
                TotalTimeMinutes = 0, // Not tracked for single run
                SummaryStatistics = new JsonSummaryStatistics
                {
                    AccuracyMean = sumAccuracy / accuracys.Count,
                    AccuracyStd = 0, // Single run, no std dev
                    MacroPrecisionMean = foldResults.Average(f => f.MacroPrecision),
                    MacroPrecisionStd = 0,
                    MacroRecallMean = foldResults.Average(f => f.MacroRecall),
                    MacroRecallStd = 0,
                    MacroF1Mean = foldResults.Average(f => f.MacroF1),
                    MacroF1Std = 0,
                    RuleCountMean = foldResults.Average(f => f.RuleCount),
                    RuleCountStd = 0,
                    AvgConditionLengthMean = foldResults.Average(f => f.AverageConditionLength),
                    AvgConditionLengthStd = 0
                },
                RunResults = new List<JsonRunResult>
                {
                    new JsonRunResult
                    {
                        RunNumber = 1,
                        AverageAccuracy = sumAccuracy / accuracys.Count,
                        AverageMacroPrecision = foldResults.Average(f => f.MacroPrecision),
                        AverageMacroRecall = foldResults.Average(f => f.MacroRecall),
                        AverageMacroF1 = foldResults.Average(f => f.MacroF1),
                        AverageRuleCount = foldResults.Average(f => f.RuleCount),
                        AverageConditionLength = foldResults.Average(f => f.AverageConditionLength),
                        FoldResults = foldResults
                    }
                }
            };

            // Save JSON report
            var jsonReportPath = $"{outputPath}SingleRun_Report_{dataset}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            string jsonString = JsonSerializer.Serialize(jsonReport, jsonOptions);
            System.IO.File.WriteAllText(jsonReportPath, jsonString);

            Console.WriteLine("\nResults Summary:");
            Console.Write("Individual accuracies: ");
            foreach (var result in accuracys)
            {
                Console.Write($"{result:F4} ");
            }
            Console.WriteLine();
            sumAccuracy = sumAccuracy / accuracys.Count;
            Console.WriteLine($"Average accuracy: {sumAccuracy:F4}");
            Console.WriteLine($"JSON report saved to: {jsonReportPath}");
        }

        static void SingleCSVTrain(string csvFilePath, string datasetName, string outputPath, int numRuns)
        {
            Console.WriteLine($"Starting single CSV training for file: {csvFilePath}");
            Console.WriteLine($"Dataset name: {datasetName}");
            Console.WriteLine($"Results will be saved to: {outputPath}");

            if (string.IsNullOrEmpty(outputPath))
            {
                outputPath = @System.Environment.CurrentDirectory + @"\result\";
            }

            if (numRuns == 1)
            {
                SingleCSVSingleRun(csvFilePath, datasetName, outputPath);
            }
            else
            {
                SingleCSVMultipleRuns(csvFilePath, datasetName, outputPath, numRuns);
            }
        }

        static void SingleCSVSingleRun(string csvFilePath, string datasetName, string outputPath)
        {
            // Create environment with single CSV file
            InterfaceEnv sample = new EnvSingleCSV(csvFilePath, datasetName, "Class", $"Single CSV: {datasetName}");
            // Use default MINIST config as a starting point - user can modify this
            var settings = GetConfig(datasetName);

            Console.WriteLine($"Starting 10-fold cross-validation for CSV file: {csvFilePath}");
            Console.WriteLine($"Results will be saved to: {outputPath}");

            double sumAccuracy = 0;
            ArrayList accuracys = new ArrayList();
            var foldResults = new List<JsonFoldResult>();
            SupportTextManipulate supportSave = new SupportTextManipulate(outputPath);

            foreach (int _id in Enumerable.Range(0, 10))
            {
                Console.WriteLine($"Processing fold: {_id}");
                if (sample.GetEnv(_id, out EnvStruct.Environment _train, out EnvStruct.Environment _test))
                {
                    settings.GetConfig(out ConfigTrain tconfig);
                    ASCSEnter ascs = new ASCSEnter();

                    ascs.TrainPlus(ref _train, ref tconfig, out Dictionary<string, Queue<RuleNeuron>> Model, ref _test);
                    Dictionary<string, double> precision, recall, f1;
                    double macroPrecision, macroRecall, macroF1;
                    double testAccuracy = CIDS.DSCI.Prediction.PredictionWithEvaluateRules.PredictTest(
                        ref Model, ref _test, out int _unMatch, out int _conflictNum,
                        out precision, out recall, out f1, out macroPrecision, out macroRecall, out macroF1);

                    var (ruleCount, avgConditionLength) = AnalyzeModel(Model);

                    accuracys.Add(testAccuracy);
                    sumAccuracy += testAccuracy;

                    // Create JSON fold result
                    var jsonFoldResult = new JsonFoldResult
                    {
                        FoldNumber = _id + 1,
                        Accuracy = testAccuracy,
                        MacroPrecision = macroPrecision,
                        MacroRecall = macroRecall,
                        MacroF1 = macroF1,
                        UncoveredInstances = _unMatch,
                        ConflictingInstances = _conflictNum,
                        Precision = new Dictionary<string, double>(precision),
                        Recall = new Dictionary<string, double>(recall),
                        F1 = new Dictionary<string, double>(f1),
                        RuleCount = ruleCount,
                        AverageConditionLength = avgConditionLength
                    };
                    foldResults.Add(jsonFoldResult);

                    Console.WriteLine($"Fold {_id} completed with accuracy: {testAccuracy:F4}, rules: {ruleCount}, avg condition length: {avgConditionLength:F2}");
                    Console.WriteLine(supportSave.SupportSave(ref Model, ref testAccuracy, ref _unMatch, ref _conflictNum, ref precision, ref recall, ref f1, ref macroPrecision, ref macroRecall, ref macroF1, ref sample, _id));
                }
            }

            // Generate JSON report for single run
            var jsonReport = new JsonReport
            {
                Dataset = datasetName,
                Generated = DateTime.Now,
                TotalRuns = 1,
                TotalTimeMinutes = 0,
                SummaryStatistics = new JsonSummaryStatistics
                {
                    AccuracyMean = sumAccuracy / accuracys.Count,
                    AccuracyStd = 0,
                    MacroPrecisionMean = foldResults.Average(f => f.MacroPrecision),
                    MacroPrecisionStd = 0,
                    MacroRecallMean = foldResults.Average(f => f.MacroRecall),
                    MacroRecallStd = 0,
                    MacroF1Mean = foldResults.Average(f => f.MacroF1),
                    MacroF1Std = 0,
                    RuleCountMean = foldResults.Average(f => f.RuleCount),
                    RuleCountStd = 0,
                    AvgConditionLengthMean = foldResults.Average(f => f.AverageConditionLength),
                    AvgConditionLengthStd = 0
                },
                RunResults = new List<JsonRunResult>
                {
                    new JsonRunResult
                    {
                        RunNumber = 1,
                        AverageAccuracy = sumAccuracy / accuracys.Count,
                        AverageMacroPrecision = foldResults.Average(f => f.MacroPrecision),
                        AverageMacroRecall = foldResults.Average(f => f.MacroRecall),
                        AverageMacroF1 = foldResults.Average(f => f.MacroF1),
                        AverageRuleCount = foldResults.Average(f => f.RuleCount),
                        AverageConditionLength = foldResults.Average(f => f.AverageConditionLength),
                        FoldResults = foldResults
                    }
                }
            };

            // Save JSON report
            var jsonReportPath = $"{outputPath}SingleCSV_Report_{datasetName}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            string jsonString = JsonSerializer.Serialize(jsonReport, jsonOptions);
            System.IO.File.WriteAllText(jsonReportPath, jsonString);

            Console.WriteLine("\nResults Summary:");
            Console.Write("Individual accuracies: ");
            foreach (var result in accuracys)
            {
                Console.Write($"{result:F4} ");
            }
            Console.WriteLine();
            sumAccuracy = sumAccuracy / accuracys.Count;
            Console.WriteLine($"Average accuracy: {sumAccuracy:F4}");
            Console.WriteLine($"JSON report saved to: {jsonReportPath}");
        }

        static void SingleCSVMultipleRuns(string csvFilePath, string datasetName, string outputPath, int numRuns)
        {
            Console.WriteLine($"Starting {numRuns} independent runs with 10-fold cross-validation for CSV file: {csvFilePath}");
            Console.WriteLine($"Results will be saved to: {outputPath}");

            var runResults = new List<RunResult>();
            var startTime = DateTime.Now;

            for (int run = 0; run < numRuns; run++)
            {
                Console.WriteLine($"\n=== Starting Run {run + 1}/{numRuns} ===");
                var runResult = ExecuteSingleCSVRun(csvFilePath, datasetName, run, outputPath);
                runResults.Add(runResult);

                Console.WriteLine($"Run {run + 1} completed - Average Accuracy: {runResult.AverageAccuracy:F4}");
            }

            var totalTime = DateTime.Now - startTime;
            GenerateCombinedReport(runResults, datasetName, outputPath, totalTime);
        }

        static RunResult ExecuteSingleCSVRun(string csvFilePath, string datasetName, int runNumber, string outputPath)
        {
            var runResult = new RunResult { RunNumber = runNumber + 1 };
            var foldResults = new List<FoldResult>();
            var runOutputPath = $"{outputPath}Run_{runNumber + 1:D2}\\";

            if (!System.IO.Directory.Exists(runOutputPath))
            {
                System.IO.Directory.CreateDirectory(runOutputPath);
            }

            SupportTextManipulate supportSave = new SupportTextManipulate(runOutputPath);
            InterfaceEnv sample = new EnvSingleCSV(csvFilePath, datasetName, "Class", $"Single CSV: {datasetName}");
            var settings = GetConfig(datasetName);

            for (int fold = 0; fold < 10; fold++)
            {
                Console.WriteLine($"  Processing fold: {fold + 1}/10");

                if (sample.GetEnv(fold, out EnvStruct.Environment _train, out EnvStruct.Environment _test))
                {
                    settings.GetConfig(out ConfigTrain tconfig);
                    ASCSEnter ascs = new ASCSEnter();

                    ascs.TrainPlus(ref _train, ref tconfig, out Dictionary<string, Queue<RuleNeuron>> Model, ref _test);

                    Dictionary<string, double> precision, recall, f1;
                    double macroPrecision, macroRecall, macroF1;
                    double testAccuracy = CIDS.DSCI.Prediction.PredictionWithEvaluateRules.PredictTest(
                        ref Model, ref _test, out int _unMatch, out int _conflictNum,
                        out precision, out recall, out f1, out macroPrecision, out macroRecall, out macroF1);

                    var (ruleCount, avgConditionLength) = AnalyzeModel(Model);

                    var foldResult = new FoldResult
                    {
                        FoldNumber = fold + 1,
                        Accuracy = testAccuracy,
                        MacroPrecision = macroPrecision,
                        MacroRecall = macroRecall,
                        MacroF1 = macroF1,
                        UncoveredInstances = _unMatch,
                        ConflictingInstances = _conflictNum,
                        Precision = new Dictionary<string, double>(precision),
                        Recall = new Dictionary<string, double>(recall),
                        F1 = new Dictionary<string, double>(f1),
                        RuleCount = ruleCount,
                        AverageConditionLength = avgConditionLength
                    };

                    foldResults.Add(foldResult);
                    runResult.FoldResults.Add(foldResult);

                    Console.WriteLine($"    Fold {fold + 1} completed with accuracy: {testAccuracy:F4}");
                    supportSave.SupportSave(ref Model, ref testAccuracy, ref _unMatch, ref _conflictNum,
                        ref precision, ref recall, ref f1, ref macroPrecision, ref macroRecall, ref macroF1, ref sample, fold);
                }
            }

            runResult.CalculateAverages();
            return runResult;
        }

        static void SingleTrain()
        {

            //InterfaceEnv sample = new EnvCIFAR10();
            //InterfaceEnv sample = new EnvSingleStress();
            //InterfaceEnv sample = new EnvSingleMusic();
            InterfaceEnv sample = new EnvSingleMNIST();
            //总正确率
            double sumAccuracy = 0;
            ArrayList accuracys = new ArrayList();
            SupportTextManipulate supportSave = new SupportTextManipulate();


            if (sample.GetEnv(0, out EnvStruct.Environment _train, out EnvStruct.Environment _test))
            {
                //InterfaceConfig settings = new ConfigCIFAR10();
                //InterfaceConfig settings = new ConfigStressSingle();
                //InterfaceConfig settings = new ConfigMusicSingle();
                InterfaceConfig settings = new ConfigMINIST();
                settings.GetConfig(out ConfigTrain tconfig);
                ASCSEnter ascs = new ASCSEnter();
                //ascs.Train(ref _train, ref tconfig, out Dictionary<string, Queue<RuleNeuron>> Model);
                //double testAccuracy = ascs.Test(ref Model, ref _test);
                ascs.TrainPlus(ref _train, ref tconfig, out Dictionary<string, Queue<RuleNeuron>> Model, ref _test);
                Dictionary<string, double> precision, recall, f1;
                double macroPrecision, macroRecall, macroF1;
                double testAccuracy = CIDS.DSCI.Prediction.PredictionWithEvaluateRules.PredictTest(
                    ref Model, ref _test, out int _unMatch, out int _conflictNum,
                    out precision, out recall, out f1, out macroPrecision, out macroRecall, out macroF1);

                var (ruleCount, avgConditionLength) = AnalyzeModel(Model);

                accuracys.Add(testAccuracy);
                sumAccuracy += testAccuracy;
                Console.WriteLine($"Complete - Accuracy: {testAccuracy:F4}, Rules: {ruleCount}, Avg Condition Length: {avgConditionLength:F2}");
                Console.WriteLine(supportSave.SupportSave(ref Model, ref testAccuracy, ref _unMatch, ref _conflictNum, ref precision, ref recall, ref f1, ref macroPrecision, ref macroRecall, ref macroF1, ref sample, 0));
            }




            foreach (var result in accuracys)
            {
                Console.Write(result.ToString());
                Console.Write(" ");
            }
            Console.WriteLine("");
            sumAccuracy = sumAccuracy / accuracys.Count;
            Console.WriteLine("Arverage accuracy: " + sumAccuracy.ToString());

        }

        public static string ExecDateDiff(DateTime dateBegin, DateTime dateEnd)
        {
            TimeSpan ts1 = new TimeSpan(dateBegin.Ticks);
            TimeSpan ts2 = new TimeSpan(dateEnd.Ticks);
            TimeSpan ts3 = ts1.Subtract(ts2).Duration();
            //秒
            return ts3.TotalSeconds.ToString();
        }

        static void MultipleRunsTrain(string dataset, string outputPath, int numRuns)
        {
            var (sample, settings) = GetDatasetConfig(dataset);

            Console.WriteLine($"Starting {numRuns} independent runs with 10-fold cross-validation for dataset: {dataset}");
            Console.WriteLine($"Results will be saved to: {outputPath}");

            var runResults = new List<RunResult>();
            var startTime = DateTime.Now;

            for (int run = 0; run < numRuns; run++)
            {
                Console.WriteLine($"\n=== Starting Run {run + 1}/{numRuns} ===");
                var runResult = ExecuteSingleRun(sample, settings, run, outputPath, dataset);
                runResults.Add(runResult);

                Console.WriteLine($"Run {run + 1} completed - Average Accuracy: {runResult.AverageAccuracy:F4}");
            }

            var totalTime = DateTime.Now - startTime;
            GenerateCombinedReport(runResults, dataset, outputPath, totalTime);
        }

        static RunResult ExecuteSingleRun(InterfaceEnv sample, InterfaceConfig settings, int runNumber, string outputPath, string dataset_name)
        {
            var runResult = new RunResult { RunNumber = runNumber + 1 };
            var foldResults = new List<FoldResult>();
            var runOutputPath = $"{outputPath}Run_{runNumber + 1:D2}\\";

            if (!System.IO.Directory.Exists(runOutputPath))
            {
                System.IO.Directory.CreateDirectory(runOutputPath);
            }

            SupportTextManipulate supportSave = new SupportTextManipulate(runOutputPath);

            for (int fold = 0; fold < 10; fold++)
            {
                Console.WriteLine($"  Processing fold: {fold + 1}/10");

                if (sample.GetEnv(fold, out EnvStruct.Environment _train, out EnvStruct.Environment _test))
                {
                    settings.GetConfig(out ConfigTrain tconfig);
                    ASCSEnter ascs = new ASCSEnter();

                    ascs.TrainPlus(ref _train, ref tconfig, out Dictionary<string, Queue<RuleNeuron>> Model, ref _test);

                    Dictionary<string, double> precision, recall, f1;
                    double macroPrecision, macroRecall, macroF1;
                    double testAccuracy = CIDS.DSCI.Prediction.PredictionWithEvaluateRules.PredictTest(
                        ref Model, ref _test, out int _unMatch, out int _conflictNum,
                        out precision, out recall, out f1, out macroPrecision, out macroRecall, out macroF1);

                    var (ruleCount, avgConditionLength) = AnalyzeModel(Model);

                    var foldResult = new FoldResult
                    {
                        FoldNumber = fold + 1,
                        Accuracy = testAccuracy,
                        MacroPrecision = macroPrecision,
                        MacroRecall = macroRecall,
                        MacroF1 = macroF1,
                        UncoveredInstances = _unMatch,
                        ConflictingInstances = _conflictNum,
                        Precision = new Dictionary<string, double>(precision),
                        Recall = new Dictionary<string, double>(recall),
                        F1 = new Dictionary<string, double>(f1),
                        RuleCount = ruleCount,
                        AverageConditionLength = avgConditionLength
                    };

                    foldResults.Add(foldResult);
                    runResult.FoldResults.Add(foldResult);

                    Console.WriteLine($"    Fold {fold + 1} completed with accuracy: {testAccuracy:F4}");
                    supportSave.SupportSave(ref Model, ref testAccuracy, ref _unMatch, ref _conflictNum,
                        ref precision, ref recall, ref f1, ref macroPrecision, ref macroRecall, ref macroF1, ref sample, fold);
                }
            }

            runResult.CalculateAverages();
            return runResult;
        }

        static void GenerateCombinedReport(List<RunResult> runResults, string dataset, string outputPath, TimeSpan totalTime)
        {
            var jsonReportPath = $"{outputPath}Combined_Report_{dataset}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var textReportPath = $"{outputPath}Combined_Report_{dataset}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            // Calculate summary statistics
            var allAccuracies = runResults.Select(r => r.AverageAccuracy).ToList();
            var allMacroPrecisions = runResults.Select(r => r.AverageMacroPrecision).ToList();
            var allMacroRecalls = runResults.Select(r => r.AverageMacroRecall).ToList();
            var allMacroF1s = runResults.Select(r => r.AverageMacroF1).ToList();
            var allRuleCounts = runResults.Select(r => r.AverageRuleCount).ToList();
            var allAvgConditionLengths = runResults.Select(r => r.AverageConditionLength).ToList();

            // Create JSON report
            var jsonReport = new JsonReport
            {
                Dataset = dataset,
                Generated = DateTime.Now,
                TotalRuns = runResults.Count,
                TotalTimeMinutes = totalTime.TotalMinutes,
                SummaryStatistics = new JsonSummaryStatistics
                {
                    AccuracyMean = allAccuracies.Average(),
                    AccuracyStd = CalculateStdDev(allAccuracies),
                    MacroPrecisionMean = allMacroPrecisions.Average(),
                    MacroPrecisionStd = CalculateStdDev(allMacroPrecisions),
                    MacroRecallMean = allMacroRecalls.Average(),
                    MacroRecallStd = CalculateStdDev(allMacroRecalls),
                    MacroF1Mean = allMacroF1s.Average(),
                    MacroF1Std = CalculateStdDev(allMacroF1s),
                    RuleCountMean = allRuleCounts.Average(),
                    RuleCountStd = CalculateStdDev(allRuleCounts),
                    AvgConditionLengthMean = allAvgConditionLengths.Average(),
                    AvgConditionLengthStd = CalculateStdDev(allAvgConditionLengths)
                }
            };

            // Convert RunResults to JsonRunResults
            foreach (var runResult in runResults)
            {
                var jsonRunResult = new JsonRunResult
                {
                    RunNumber = runResult.RunNumber,
                    AverageAccuracy = runResult.AverageAccuracy,
                    AverageMacroPrecision = runResult.AverageMacroPrecision,
                    AverageMacroRecall = runResult.AverageMacroRecall,
                    AverageMacroF1 = runResult.AverageMacroF1,
                    AverageRuleCount = runResult.AverageRuleCount,
                    AverageConditionLength = runResult.AverageConditionLength
                };

                foreach (var foldResult in runResult.FoldResults)
                {
                    var jsonFoldResult = new JsonFoldResult
                    {
                        FoldNumber = foldResult.FoldNumber,
                        Accuracy = foldResult.Accuracy,
                        MacroPrecision = foldResult.MacroPrecision,
                        MacroRecall = foldResult.MacroRecall,
                        MacroF1 = foldResult.MacroF1,
                        UncoveredInstances = foldResult.UncoveredInstances,
                        ConflictingInstances = foldResult.ConflictingInstances,
                        Precision = new Dictionary<string, double>(foldResult.Precision),
                        Recall = new Dictionary<string, double>(foldResult.Recall),
                        F1 = new Dictionary<string, double>(foldResult.F1),
                        RuleCount = foldResult.RuleCount,
                        AverageConditionLength = foldResult.AverageConditionLength
                    };
                    jsonRunResult.FoldResults.Add(jsonFoldResult);
                }

                jsonReport.RunResults.Add(jsonRunResult);
            }

            // Save JSON report
            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            string jsonString = JsonSerializer.Serialize(jsonReport, jsonOptions);
            System.IO.File.WriteAllText(jsonReportPath, jsonString);

            // Also save text report for backward compatibility
            using (var writer = new System.IO.StreamWriter(textReportPath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine($"CIDS Combined Report - {dataset}");
                writer.WriteLine($"Generated: {DateTime.Now}");
                writer.WriteLine($"Total Runs: {runResults.Count}");
                writer.WriteLine($"Total Time: {totalTime.TotalMinutes:F2} minutes");
                writer.WriteLine(new string('=', 80));
                writer.WriteLine();

                writer.WriteLine("SUMMARY STATISTICS");
                writer.WriteLine(new string('-', 40));
                writer.WriteLine($"Accuracy - Mean: {allAccuracies.Average():F4}, Std: {CalculateStdDev(allAccuracies):F4}");
                writer.WriteLine($"Macro Precision - Mean: {allMacroPrecisions.Average():F4}, Std: {CalculateStdDev(allMacroPrecisions):F4}");
                writer.WriteLine($"Macro Recall - Mean: {allMacroRecalls.Average():F4}, Std: {CalculateStdDev(allMacroRecalls):F4}");
                writer.WriteLine($"Macro F1 - Mean: {allMacroF1s.Average():F4}, Std: {CalculateStdDev(allMacroF1s):F4}");
                writer.WriteLine($"Rule Count - Mean: {allRuleCounts.Average():F2}, Std: {CalculateStdDev(allRuleCounts):F2}");
                writer.WriteLine($"Avg Condition Length - Mean: {allAvgConditionLengths.Average():F2}, Std: {CalculateStdDev(allAvgConditionLengths):F2}");
                writer.WriteLine();

                writer.WriteLine("INDIVIDUAL RUN RESULTS");
                writer.WriteLine(new string('-', 40));
                writer.WriteLine("Run\tAccuracy\tMacroP\tMacroR\tMacroF1\tRules\tAvgCondLen");
                writer.WriteLine(new string('-', 40));

                for (int i = 0; i < runResults.Count; i++)
                {
                    var run = runResults[i];
                    writer.WriteLine($"{run.RunNumber:D2}\t{run.AverageAccuracy:F4}\t{run.AverageMacroPrecision:F4}\t{run.AverageMacroRecall:F4}\t{run.AverageMacroF1:F4}\t{run.AverageRuleCount:F1}\t{run.AverageConditionLength:F2}");
                }
                writer.WriteLine();

                writer.WriteLine("DETAILED FOLD RESULTS");
                writer.WriteLine(new string('-', 40));

                for (int i = 0; i < runResults.Count; i++)
                {
                    var run = runResults[i];
                    writer.WriteLine($"Run {run.RunNumber}:");

                    for (int j = 0; j < run.FoldResults.Count; j++)
                    {
                        var fold = run.FoldResults[j];
                        writer.WriteLine($"  Fold {fold.FoldNumber:D2}: Acc={fold.Accuracy:F4}, P={fold.MacroPrecision:F4}, R={fold.MacroRecall:F4}, F1={fold.MacroF1:F4}, Rules={fold.RuleCount}, AvgCondLen={fold.AverageConditionLength:F2}");
                    }
                    writer.WriteLine();
                }
            }

            var avgAccuracy = allAccuracies.Average();
            var stdAccuracy = CalculateStdDev(allAccuracies);
            Console.WriteLine($"\nCombined reports saved to:");
            Console.WriteLine($"  JSON: {jsonReportPath}");
            Console.WriteLine($"  Text: {textReportPath}");
            Console.WriteLine($"Total execution time: {totalTime.TotalMinutes:F2} minutes");
            Console.WriteLine($"\nFinal Results:");
            Console.WriteLine($"Average Accuracy: {avgAccuracy:F4} ± {stdAccuracy:F4}");
            Console.WriteLine($"Average Rule Count: {allRuleCounts.Average():F1} ± {CalculateStdDev(allRuleCounts):F1}");
            Console.WriteLine($"Average Condition Length: {allAvgConditionLengths.Average():F2} ± {CalculateStdDev(allAvgConditionLengths):F2}");
            Console.WriteLine($"Best Run: {allAccuracies.IndexOf(allAccuracies.Max()) + 1} ({allAccuracies.Max():F4})");
            Console.WriteLine($"Worst Run: {allAccuracies.IndexOf(allAccuracies.Min()) + 1} ({allAccuracies.Min():F4})");
        }

        static double CalculateStdDev(List<double> values)
        {
            if (values.Count == 0) return 0;

            var mean = values.Average();
            var sumSquaredDiff = values.Sum(x => Math.Pow(x - mean, 2));
            return Math.Sqrt(sumSquaredDiff / values.Count);
        }

        static (int ruleCount, double avgConditionLength) AnalyzeModel(Dictionary<string, Queue<RuleNeuron>> model)
        {
            int totalRules = 0;
            int totalConditions = 0;

            foreach (var labelRules in model.Values)
            {
                foreach (var rule in labelRules)
                {
                    totalRules++;
                    // Count conditions: 1 (Receptor) + Channel.Length + Synapse.Length
                    totalConditions += 1 + rule.Channel.Length + rule.Synapse.Length;
                }
            }

            double avgConditionLength = totalRules > 0 ? (double)totalConditions / totalRules : 0;
            return (totalRules, avgConditionLength);
        }

        private static AppOptions LoadOptions(string[] args)
        {
            // Priority: explicit --config, then default file, then CLI positional fallback
            string configPath = null;
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], "--config", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    configPath = args[i + 1];
                    break;
                }
            }

            if (string.IsNullOrEmpty(configPath))
            {
                var defaultPath = Path.Combine(System.Environment.CurrentDirectory, "cids.settings.json");
                if (File.Exists(defaultPath)) configPath = defaultPath;
            }

            AppOptions options = null;
            if (!string.IsNullOrEmpty(configPath) && File.Exists(configPath))
            {
                try
                {
                    var json = File.ReadAllText(configPath);
                    options = JsonSerializer.Deserialize<AppOptions>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: failed to parse config '{configPath}': {ex.Message}");
                }
            }

            if (options == null) options = new AppOptions();

            // If no PreferConfig or no values, fallback to positional args for backward compatibility
            if (!options.PreferConfig || (string.IsNullOrWhiteSpace(options.Dataset) && string.IsNullOrWhiteSpace(options.CsvPath)))
            {
                if (args.Length > 0 && !args[0].StartsWith("--"))
                {
                    var first = args[0];
                    if (first.StartsWith("csv:"))
                    {
                        options.CsvPath = first.Substring(4);
                    }
                    else
                    {
                        options.Dataset = first;
                    }
                }
                if (args.Length > 1 && !args[1].StartsWith("--")) options.OutputPath = args[1];
                if (args.Length > 2 && int.TryParse(args[2], out int runs)) options.NumRuns = runs;
            }

            return options;
        }

    }
}
