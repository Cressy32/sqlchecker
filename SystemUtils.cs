using Microsoft.Win32;

namespace SQLServerRequirementsChecker
{
    public static class SystemUtils
    {
        public static int GetWindowsBuildNumber()
        {
            try
            {
                using (RegistryKey key =
                    Registry.LocalMachine.OpenSubKey(
                        @"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        object value = key.GetValue("CurrentBuildNumber");

                        if (value != null)
                        {
                            int build;
                            if (int.TryParse(value.ToString(), out build))
                            {
                                return build;
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return 0;
        }

        public static int GetDotNetFrameworkRelease()
        {
            try
            {
                using (RegistryKey ndpKey =
                    RegistryKey.OpenBaseKey(
                        RegistryHive.LocalMachine,
                        RegistryView.Registry32)
                    .OpenSubKey(
                        @"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full\"))
                {
                    if (ndpKey != null)
                    {
                        object releaseKey = ndpKey.GetValue("Release");
                        if (releaseKey != null)
                        {
                            return (int)releaseKey;
                        }
                    }
                }
            }
            catch
            {
            }

            return 0;
        }
    }
}
