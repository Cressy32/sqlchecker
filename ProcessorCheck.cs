
using System;
using System.Management;
using System.Threading.Tasks;

namespace SQLServerRequirementsChecker
{
    public class ProcessorCheck : ISystemCheck
    {
        public string Name
        {
            get { return "Processor"; }
        }

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    string processorName = "Unknown";
                    string manufacturer = "Unknown";
                    double speedGHz = 0;

                    using (ManagementObjectSearcher searcher =
                        new ManagementObjectSearcher("SELECT * FROM Win32_Processor"))
                    {
                        foreach (ManagementObject cpu in searcher.Get())
                        {
                            if (cpu["Name"] != null)
                                processorName = cpu["Name"].ToString().Trim();

                            if (cpu["Manufacturer"] != null)
                                manufacturer = cpu["Manufacturer"].ToString().Trim();

                            if (cpu["MaxClockSpeed"] != null)
                                speedGHz = Convert.ToDouble(cpu["MaxClockSpeed"]) / 1000.0;

                            break;
                        }
                    }

                    string nameLower = processorName.ToLower();
                    string manufLower = manufacturer.ToLower();

                    bool supportedVendor =
                        nameLower.Contains("intel") ||
                        nameLower.Contains("amd") ||
                        manufLower.Contains("intel") ||
                        manufLower.Contains("amd");

                    if (!supportedVendor)
                    {
                        return new CheckResult(
                            Name,
                            false,
                            processorName + " (unsupported CPU vendor)"
                        );
                    }

                    // Option A: if the CPU name already includes "@ x.xxGHz", don't append again.
                    string displayName;
                    if (processorName.IndexOf("@") >= 0)
                    {
                        displayName = processorName;
                    }
                    else
                    {
                        displayName = string.Format("{0} @ {1:F2} GHz", processorName, speedGHz);
                    }

                    if (speedGHz < 1.4)
                    {
                        return new CheckResult(
                            Name,
                            false,
                            displayName + " (below 1.4 GHz minimum)"
                        );
                    }

                    return new CheckResult(
                        Name,
                        true,
                        displayName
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
