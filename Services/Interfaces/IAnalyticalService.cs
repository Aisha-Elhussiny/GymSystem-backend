using GymSystem_backend.ViewModels.AnalyticalModel;

namespace GymSystem_backend.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
