using System.Threading.Tasks;
namespace SQLServerRequirementsChecker
{
    public interface ISystemCheck
    {
        string Name { get; }
        Task<CheckResult> RunAsync();
    }
}