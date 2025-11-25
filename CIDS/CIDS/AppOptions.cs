using System.Text.Json.Serialization;

namespace CIDS
{
    public class AppOptions
    {
        public string Dataset { get; set; }
        public string OutputPath { get; set; }
        public int NumRuns { get; set; } = 1;

        // Single CSV mode
        public string CsvPath { get; set; }
        public string CsvLabelColumn { get; set; } = "Class";

        // When true, prefer values from this file over CLI
        public bool PreferConfig { get; set; } = true;
    }
}



