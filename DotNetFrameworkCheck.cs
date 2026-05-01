using System;
using System.Threading.Tasks;

namespace SQLServerRequirementsChecker
{
    public class DotNetFrameworkCheck : ISystemCheck
    {
        public string Name
        {
            get { return ".NET Framework"; }
        }

        public Task<CheckResult> RunAsync()
        {
            return Task.Factory.StartNew(() =>
            {
                try
                {
                    int release = SystemUtils.GetDotNetFrameworkRelease();

                    if (release >= 394802)
                        return new CheckResult(Name, true, ".NET Framework 4.6.2 or newer installed");

                    return new CheckResult(Name, false, "Version too old (4.6.2 or newer required)");
                }
                catch (Exception ex)
                {
                    return new CheckResult(Name, false, "Error: " + ex.Message);
                }
            });
        }
    }
}