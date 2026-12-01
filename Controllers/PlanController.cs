using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Classes;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepositories planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanController(IPlanRepositories PlanRepo , IMembershipRepository MembershipRepo)
        {
            planRepo = PlanRepo;
            membershipRepo = MembershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetPlansAsync();
           var PlanVM = plans.Select(p => new PlanViewModel
           {
               Id = p.Id,
               Name = p.Name,
               Price = p.Price,
               Description = p.Description,
               DurationDays = p.DurationDays,
               IsActive = p.IsActive
           });

            return View(PlanVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var HasMembership = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now , ct);
            if(HasMembership)
            {
                return RedirectToAction(nameof(Index));
            }
        
            EditPlanViewModel PlanVM = new EditPlanViewModel
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
            };


            return    View(PlanVM );
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Plan plan, CancellationToken ct )
        {
            var dbPlan = await planRepo.GetByIdAsync(plan.Id);
            if (dbPlan is null || !dbPlan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var HasMembership = await membershipRepo.AnyAsync(m => m.PlanId == plan.Id && m.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
                return RedirectToAction(nameof(Index));
            }
            plan.Price = dbPlan.Price;
            plan.Description = dbPlan.Description;
            plan.DurationDays = dbPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;


            var result = await planRepo.UpdataAsync(ct);
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            return View(plan);


        }
    }
}
