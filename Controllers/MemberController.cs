using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Member;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem_backend.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService ,
                                IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result =await memberService.GetAllMemberAsync(ct);
            return View(result);
        }

        [Authorize]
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
        [Authorize(Roles ="SuperAdmin")]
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
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id , UpdateMemberViewModel updateMember ,CancellationToken ct =default)
        {
           if (!ModelState.IsValid)
            {
                return View(updateMember);
            }
            var result = await memberService.UpdateMemberAsync(id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member.");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id ,CancellationToken ct = default)
        {
            var memberVM =await memberService.GetMemberDetailsAsync(id, ct);
            if(memberVM is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }


        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
               
            }
            else
            TempData["SuccessMessage"] = "Member deleted successfully.";

            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();

            var file = attachmentService.GetFile(photo, "MembersPhoto");
            if (file is null) return NotFound();

            return File(file.Value.stream, file.Value.ContentType);
        }

    }
}
