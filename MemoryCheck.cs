using System;
using System.Management;
using System.Threading.Tasks;

namespace SQLServerRequirementsChecker
{
    public class MemoryCheck : ISystemCheck
    {
        public string Name
        {
            get { return "Memory (RAM)"; }
        }

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    ulong totalMB = 0;

                    using (ManagementObjectSearcher searcher =
                        new ManagementObjectSearcher(
                            "SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                    {
                        foreach (ManagementObject m in searcher.Get())
                        {
                            if (m["TotalPhysicalMemory"] != null)
                            {
                                totalMB = Convert.ToUInt64(m["TotalPhysicalMemory"])
                                          / (1024 * 1024);
                            }
                            break;
                        }
                    }

                    double gb = totalMB / 1024.0;

                    if (totalMB < 1024)
                    {
                        return new CheckResult(
                            Name,
                            false,
                            string.Format(
                                "{0:F2} GB (minimum 1 GB required)",
                                gb
                            )
                        );
                    }

                    return new CheckResult(
                        Name,
                        true,
                        string.Format("{0:F2} GB installed", gb)
                    );
                }
                catch (Exception ex)
                {
                    return new CheckResult(
                        Name,
                        false,
                        "Error: " + ex.Message
                    );
                }
            });
        }
    }
}