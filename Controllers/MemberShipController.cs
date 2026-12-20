using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.MemberShip;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem_backend.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await memberShipService.GetAllMemberShipAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(
                await memberShipService.GetMemberForDropDownAsync(ct),
                "Id", "Name");

            ViewBag.Plans = new SelectList(
                await memberShipService.GetPlanForDropDownAsync(ct),
                "Id", "Name");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create( CreateMemberShipViewModel createmembership,
                                                   CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await memberShipService
                    .CreateMemberShipAsync(createmembership, ct);

                if (result)
                {
                    TempData["SuccessMessage"] =
                        "Membership created successfully.";

                    return RedirectToAction("Index");
                }

                ModelState.AddModelError(string.Empty,
                    "Failed to create membership. Please check the input data.");
            }

            ViewBag.Members = new SelectList(
                await memberShipService.GetMemberForDropDownAsync(ct),
                "Id", "Name");

            ViewBag.Plans = new SelectList(
                await memberShipService.GetPlanForDropDownAsync(ct),
                "Id", "Name");

            return View(createmembership);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var result = await memberShipService.CancelMemberShipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership. Please try again.";
            }
          
                return RedirectToAction("Index");
       
        }

    }
}
