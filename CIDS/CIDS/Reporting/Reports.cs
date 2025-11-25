using System;
using System.Collections.Generic;

namespace CIDS.Reporting
{
    public class RunResult
    {
        public int RunNumber { get; set; }
        public List<FoldResult> FoldResults { get; set; } = new List<FoldResult>();
        public double AverageAccuracy { get; set; }
        public double AverageMacroPrecision { get; set; }
        public double AverageMacroRecall { get; set; }
        public double AverageMacroF1 { get; set; }
        public double AverageRuleCount { get; set; }
        public double AverageConditionLength { get; set; }

        public void CalculateAverages()
        {
            if (FoldResults.Count == 0) return;

            AverageAccuracy = System.Linq.Enumerable.Average(FoldResults, f => f.Accuracy);
            AverageMacroPrecision = System.Linq.Enumerable.Average(FoldResults, f => f.MacroPrecision);
            AverageMacroRecall = System.Linq.Enumerable.Average(FoldResults, f => f.MacroRecall);
            AverageMacroF1 = System.Linq.Enumerable.Average(FoldResults, f => f.MacroF1);
            AverageRuleCount = System.Linq.Enumerable.Average(FoldResults, f => f.RuleCount);
            AverageConditionLength = System.Linq.Enumerable.Average(FoldResults, f => f.AverageConditionLength);
        }
    }

    public class FoldResult
    {
        public int FoldNumber { get; set; }
        public double Accuracy { get; set; }
        public double MacroPrecision { get; set; }
        public double MacroRecall { get; set; }
        public double MacroF1 { get; set; }
        public int UncoveredInstances { get; set; }
        public int ConflictingInstances { get; set; }
        public Dictionary<string, double> Precision { get; set; }
        public Dictionary<string, double> Recall { get; set; }
        public Dictionary<string, double> F1 { get; set; }
        public int RuleCount { get; set; }
        public double AverageConditionLength { get; set; }
    }

    public class JsonFoldResult
    {
        public int FoldNumber { get; set; }
        public double Accuracy { get; set; }
        public double MacroPrecision { get; set; }
        public double MacroRecall { get; set; }
        public double MacroF1 { get; set; }
        public int UncoveredInstances { get; set; }
        public int ConflictingInstances { get; set; }
        public Dictionary<string, double> Precision { get; set; }
        public Dictionary<string, double> Recall { get; set; }
        public Dictionary<string, double> F1 { get; set; }
        public int RuleCount { get; set; }
        public double AverageConditionLength { get; set; }
    }

    public class JsonRunResult
    {
        public int RunNumber { get; set; }
        public double AverageAccuracy { get; set; }
        public double AverageMacroPrecision { get; set; }
        public double AverageMacroRecall { get; set; }
        public double AverageMacroF1 { get; set; }
        public double AverageRuleCount { get; set; }
        public double AverageConditionLength { get; set; }
        public List<JsonFoldResult> FoldResults { get; set; } = new List<JsonFoldResult>();
    }

    public class JsonSummaryStatistics
    {
        public double AccuracyMean { get; set; }
        public double AccuracyStd { get; set; }
        public double MacroPrecisionMean { get; set; }
        public double MacroPrecisionStd { get; set; }
        public double MacroRecallMean { get; set; }
        public double MacroRecallStd { get; set; }
        public double MacroF1Mean { get; set; }
        public double MacroF1Std { get; set; }
        public double RuleCountMean { get; set; }
        public double RuleCountStd { get; set; }
        public double AvgConditionLengthMean { get; set; }
        public double AvgConditionLengthStd { get; set; }
    }

    public class JsonReport
    {
        public string Dataset { get; set; }
        public DateTime Generated { get; set; }
        public int TotalRuns { get; set; }
        public double TotalTimeMinutes { get; set; }
        public JsonSummaryStatistics SummaryStatistics { get; set; }
        public List<JsonRunResult> RunResults { get; set; } = new List<JsonRunResult>();
    }
}



