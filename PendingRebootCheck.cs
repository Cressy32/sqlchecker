using System;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace SQLServerRequirementsChecker
{
    public class PendingRebootCheck : ISystemCheck
    {
        public string Name
        {
            get { return "Pending Reboots"; }
        }

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    if (Registry.LocalMachine.OpenSubKey(
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\WindowsUpdate\Auto Update\RebootRequired") != null)
                    {
                        return new CheckResult(Name, false, "Windows Update requires a reboot");
                    }

                    if (Registry.LocalMachine.OpenSubKey(
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Component Based Servicing\RebootPending") != null)
                    {
                        return new CheckResult(Name, false, "Component servicing requires a reboot");
                    }

                    return new CheckResult(Name, true, "No pending reboots");
                }
                catch (Exception ex)
                {
                    return new CheckResult(Name, true, "Error checking reboot status: " + ex.Message);
                }
            });
        }
    }
}
