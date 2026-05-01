using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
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

        // Environment variable name to override fsutil output from a text file
        private const string OverrideEnvVar = "SQLCHECKER_SECTORINFO_PATH";

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    // 1) Check for override file
                    string overridePath = Environment.GetEnvironmentVariable(OverrideEnvVar);
                    if (!string.IsNullOrEmpty(overridePath))
                    {
                        return EvaluateFromOverrideFile(overridePath);
                    }

                    // 2) Otherwise run fsutil normally (STRICT)
                    return EvaluateFromFsutil();
                }
                catch (Exception ex)
                {
                    return new CheckResult(Name, false, "Error: " + ex.Message);
                }
            });
        }

        private CheckResult EvaluateFromOverrideFile(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new CheckResult(Name, false, "Override file not found: " + path);
                }

                string text = File.ReadAllText(path);

                if (string.IsNullOrEmpty(text))
                {
                    return new CheckResult(Name, false, "Override file was empty: " + path);
                }

                Dictionary<string, int> kv = ParseFsutilOutput(text);
                return EvaluateStrict(kv, "Override file");
            }
            catch (Exception ex)
            {
                return new CheckResult(Name, false, "Override read failed: " + ex.Message);
            }
        }

        private CheckResult EvaluateFromFsutil()
        {
            string root = Path.GetPathRoot(Environment.SystemDirectory);
            if (string.IsNullOrEmpty(root))
                return new CheckResult(Name, false, "Unable to determine system drive.");

            string drive = root.TrimEnd('\\'); // fsutil expects "C:"

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "fsutil";
            psi.Arguments = "fsinfo sectorinfo " + drive;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.CreateNoWindow = true;

            string stdout;
            string stderr;
            int exitCode;

            using (Process p = Process.Start(psi))
            {
                stdout = p.StandardOutput.ReadToEnd();
                stderr = p.StandardError.ReadToEnd();
                p.WaitForExit();
                exitCode = p.ExitCode;
            }

            if (exitCode != 0)
            {
                string msg = "fsutil failed (exit code " + exitCode + ").";
                if (!string.IsNullOrEmpty(stderr))
                    msg += " " + stderr.Trim();
                return new CheckResult(Name, false, msg);
            }

            if (string.IsNullOrEmpty(stdout))
                return new CheckResult(Name, false, "fsutil returned no output.");

            Dictionary<string, int> kv = ParseFsutilOutput(stdout);
            return EvaluateStrict(kv, "fsutil");
        }

        // STRICT evaluation:
        // - Must have LogicalBytesPerSector
        // - Must have at least one physical/effective physical key
        // - Any relevant value > 4096 => FAIL
        private CheckResult EvaluateStrict(Dictionary<string, int> kv, string source)
        {
            int logical;
            if (!kv.TryGetValue("LogicalBytesPerSector", out logical))
                return new CheckResult(Name, false, "LogicalBytesPerSector not found (" + source + ").");

            string[] physicalKeys = new string[]
            {
                "PhysicalBytesPerSectorForAtomicity",
                "PhysicalBytesPerSectorForPerformance",
                "FileSystemEffectivePhysicalBytesPerSectorForAtomicity",
                "FileSystemEffectivePhysicalBytesPerSectorForPerformance"
            };

            List<string> present = new List<string>();
            for (int i = 0; i < physicalKeys.Length; i++)
            {
                if (kv.ContainsKey(physicalKeys[i]))
                    present.Add(physicalKeys[i]);
            }

            if (present.Count == 0)
                return new CheckResult(Name, false, "Physical/effective sector size not found (" + source + ").");

            // Fail if any relevant value > 4096
            if (logical > 4096)
                return new CheckResult(Name, false, "LogicalBytesPerSector=" + logical + " (must be <= 4096)");

            for (int i = 0; i < present.Count; i++)
            {
                string k = present[i];
                int v = kv[k];
                if (v > 4096)
                    return new CheckResult(Name, false, k + "=" + v + " (must be <= 4096)");
            }

            // PASS summary: show logical + prefer effective physical values if present
            string details = "Logical=" + logical;

            int effA, effP, physA, physP;
            bool hasEffA = kv.TryGetValue("FileSystemEffectivePhysicalBytesPerSectorForAtomicity", out effA);
            bool hasEffP = kv.TryGetValue("FileSystemEffectivePhysicalBytesPerSectorForPerformance", out effP);
            bool hasPhysA = kv.TryGetValue("PhysicalBytesPerSectorForAtomicity", out physA);
            bool hasPhysP = kv.TryGetValue("PhysicalBytesPerSectorForPerformance", out physP);

            if (hasEffA || hasEffP)
            {
                if (hasEffA) details += ", EffectiveAtomicity=" + effA;
                if (hasEffP) details += ", EffectivePerformance=" + effP;
            }
            else
            {
                if (hasPhysA) details += ", PhysicalAtomicity=" + physA;
                if (hasPhysP) details += ", PhysicalPerformance=" + physP;
            }

            // annotate source if override in use
            if (source == "Override file")
                details += " (test override)";

            return new CheckResult(Name, true, details);
        }

        private static Dictionary<string, int> ParseFsutilOutput(string output)
        {
            Dictionary<string, int> kv = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;

                int idx = line.IndexOf(':');
                if (idx < 0) continue;

                string key = line.Substring(0, idx).Trim();
                string valText = line.Substring(idx + 1).Trim();

                int val;
                if (TryParseNumber(valText, out val))
                {
                    if (!kv.ContainsKey(key))
                        kv.Add(key, val);
                }
            }

            return kv;
        }

        private static bool TryParseNumber(string text, out int value)
        {
            value = 0;
            if (string.IsNullOrEmpty(text))
                return false;

            text = text.Trim();

            // support hex if it ever appears
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                string hex = text.Substring(2);
                return int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            }

            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
    }
}