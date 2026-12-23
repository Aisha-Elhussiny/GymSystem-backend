using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Classes;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var PlanVM = await planService.GetAllPlanAsync(ct);

            return View(PlanVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {

            var PlanVM =await planService.GetPLanToUpdateAsync(id, ct);
            if(PlanVM is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated !";
                return RedirectToAction(nameof(Index));
            }


            return    View(PlanVM );
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan, CancellationToken ct )
        {
            if(!ModelState.IsValid) return View(plan);
            
            var result = await planService.UpdatePlanAsync(id,plan,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
                return View(plan);
            }


        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct = default)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if(result)
                TempData["SuccessMessage"] = "Plan Status Updated Successfully!";
             
            else
                TempData["ErrorMessage"] = "Failed to update the plan status. Please try again.";
                

            
            return RedirectToAction(nameof(Index));

        }
    }
}
