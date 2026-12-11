using System.Threading.Tasks;

namespace etlc_rms.Common
{
    public interface IModuleView
    {
        string PageTitle { get; }
        Task LoadDataAsync();
    }
}
