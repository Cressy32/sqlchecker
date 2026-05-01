using System;
using System.IO;
using System.Threading.Tasks;

namespace SQLServerRequirementsChecker
{
    public class DiskSpaceCheck : ISystemCheck
    {
        public string Name
        {
            get { return "Disk Space"; }
        }

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    string systemDriveRoot = Path.GetPathRoot(Environment.SystemDirectory);
                    DriveInfo drive = new DriveInfo(systemDriveRoot);

                    long freeSpaceGB = drive.AvailableFreeSpace / (1024 * 1024 * 1024);

                    if (freeSpaceGB < 6)
                    {
                        return new CheckResult(
                            Name,
                            false,
                            freeSpaceGB + " GB free (minimum 6 GB required)"
                        );
                    }

                    return new CheckResult(
                        Name,
                        true,
                        freeSpaceGB + " GB available on " + drive.Name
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
