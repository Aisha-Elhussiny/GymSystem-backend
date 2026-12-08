using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem_backend.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result =await memberService.GetAllMemberAsync(ct);
            return View(result);
        }

        public async Task<IActionResult> Details(int id , CancellationToken ct =default)
        {
            var result =await memberService.GetMemberDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Create(CreateMemberViewModel NewMember , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(NewMember);
            }
            var result =await memberService.AddAsync(NewMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to add member.");
                return View(NewMember);
            }
            TempData["SuccessMessage"] = "Member added successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
