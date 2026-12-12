using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Plan;
using System.Numerics;

namespace GymSystem_backend.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepositories planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepositories planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetPlansAsync(null);
            var PlanVM = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return PlanVM;
        }

        public async Task<EditPlanViewModel?> GetPLanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
          
            var HasMembership = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMembership) return null;
            EditPlanViewModel PlanVM = new EditPlanViewModel
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
            };
            return PlanVM;

        }



        public async Task<bool> UpdatePlanAsync(
       int id, EditPlanViewModel Plan, CancellationToken ct = default)
        {
            var dbPlan = await planRepo.GetByIdAsync(id, ct);

            if (dbPlan is null || !dbPlan.IsActive)
                return false;

            var HasMembership = await membershipRepo.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (HasMembership)
                return false;

            dbPlan.Price = Plan.Price;
            dbPlan.Description = Plan.Description;
            dbPlan.DurationDays = Plan.DurationDays;
            dbPlan.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdataAsync(ct);

            if (result > 0)
                return true;

            return false;
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var hasMembership = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if(hasMembership) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
          return await  planRepo.UpdataAsync(ct)>0;


        }
    }
}
