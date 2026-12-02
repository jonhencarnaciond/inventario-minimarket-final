using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaTests
{
    public class ScenarioResult
    {
        public string UserStory { get; set; } = "";
        public string Scenario { get; set; } = "";
        public bool Passed { get; set; }
        public string Message { get; set; } = "";
        public string Screenshot { get; set; } = "";
        public double DurationSeconds { get; set; }
        public DateTime Time { get; set; }
    }
}
