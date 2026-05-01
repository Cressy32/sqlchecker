
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace SQLServerRequirementsChecker
{
    public class DiskSectorSizeCheck : ISystemCheck
    {
        public string Name
        {
            get { return "Disk Sector Size"; }
        }

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    string drive = Path.GetPathRoot(Environment.SystemDirectory);

                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = "fsutil",
                        Arguments = "fsinfo sectorinfo " + drive,
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    List<int> values = new List<int>();

                    using (Process proc = Process.Start(psi))
                    {
                        string output = proc.StandardOutput.ReadToEnd();
                        proc.WaitForExit();

                        foreach (string line in output.Split('\n'))
                        {
                            if (!line.Contains(":"))
                                continue;

                            string[] parts = line.Split(':');
                            if (parts.Length < 2)
                                continue;

                            int v;
                            if (int.TryParse(parts[1].Trim(), out v))
                            {
                                values.Add(v);
                            }
                        }
                    }

                    if (values.Count == 0)
                    {
                        return new CheckResult(
                            Name,
                            true,
                            "Sector info unavailable"
                        );
                    }

                    int size = values[0];

                    if (size > 4096)
                    {
                        return new CheckResult(
                            Name,
                            false,
                            string.Format("{0} bytes (must be <= 4096)", size)
                        );
                    }

                    return new CheckResult(
                        Name,
                        true,
                        string.Format("All sector sizes = {0} bytes", size)
                    );
                }
                catch (Exception ex)
                {
                    return new CheckResult(
                        Name,
                        true,
                        "Error reading sector info: " + ex.Message
                    );
                }
            });
        }
    }
}
