using GymSystem_backend.ViewModels.MemberShip;

namespace GymSystem_backend.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMembership, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct = default); 

    }
}
