namespace SQLServerRequirementsChecker
{
    public class CheckResult
    {
        public string CheckName { get; set; }
        public bool Passed { get; set; }
        public string Details { get; set; }

        public CheckResult(string name, bool passed, string details)
        {
            CheckName = name;
            Passed = passed;
            Details = details;
        }
    }
}
