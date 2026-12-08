using GymSystem_backend.ViewModels.Plan;

namespace GymSystem_backend.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct =default);
        Task<EditPlanViewModel?> GetPLanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, EditPlanViewModel Plan, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
