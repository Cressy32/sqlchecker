using System;
using System.Threading.Tasks;

namespace SQLServerRequirementsChecker
{
    public class OperatingSystemCheck : ISystemCheck
    {
        public string Name
        {
            get { return "Operating System"; }
        }

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    int build = SystemUtils.GetWindowsBuildNumber();

                    if (!Environment.Is64BitOperatingSystem)
                        return new CheckResult(Name, false, "32-bit OS detected (64-bit required)");

                    bool supported = false;
                    string os;

                    if (build >= 26100)
                    {
                        os = "Windows 11 24H2+ (Build " + build + ")";
                        supported = true;
                    }
                    else if (build >= 22000)
                    {
                        os = "Windows 11 (Build " + build + ")";
                        supported = true;
                    }
                    else if (build >= 10240)
                    {
                        os = "Windows 10 (Build " + build + ")";
                        supported = true;
                    }
                    else
                    {
                        os = "Unsupported Windows version (Build " + build + ")";
                    }

                    return new CheckResult(Name, supported, os + " - 64-bit");
                }
                catch (Exception ex)
                {
                    return new CheckResult(Name, false, "Error: " + ex.Message);
                }
            });
        }
    }
}