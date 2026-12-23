using AutoMapper;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.MemberShip;

namespace GymSystem_backend.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IPlanRepositories planRepo;

        public MemberShipService(IMembershipRepository membershipRepo ,
                                 IMapper mapper,
                                 IGenericRepository<Member> memberRepo,
                                 IPlanRepositories planRepo)
        {
            this.membershipRepo = membershipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
           
            
        }

        public async Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct = default)
        {
           var membership = await membershipRepo.GetFirstOrDefault(m => m.Id == membershipId && m.EndDate > DateTime.Now, ct);
            if (membership is null) return false;
           
           if(membership.StartDate > DateTime.Now)
            {
                return await membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await membershipRepo.UpdateAsync(membership, ct) > 0;
            }

        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMembership, CancellationToken ct = default)
        {
            if(await membershipRepo.AnyAsync(m => m.MemberId == createMembership.MemberId,ct )) return false;
            var plan = await planRepo.GetByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;
            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now) return false;
            var latestEndDate = await membershipRepo.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now, ct);
            if(latestEndDate.HasValue && startDate < latestEndDate.Value) 
                startDate = latestEndDate.Value;

            var membership = new MemberShip
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
           return await membershipRepo.AddAsync(membership, ct) > 0 ;

        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
           var memberships =await membershipRepo.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            var membershipViewModel = mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            return membershipViewModel;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
            
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default)
        {
          var plans = await planRepo.GetPlansAsync(p => p.IsActive == true, ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
