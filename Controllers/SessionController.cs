using Microsoft.AspNetCore.Mvc.Rendering;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend.Controllers;

[AutoValidateAntiforgeryToken]
public class SessionController : Controller
{
    private readonly ISessionService service;
    private readonly ILogger<SessionController> logger;

    public SessionController(ISessionService service, ILogger<SessionController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await service.GetAllAsync(ct));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var session = await service.GetDetailsAsync(id, ct);
        if (session == null) return MissingSession();
        return View(session);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadTrainersAsync(ct);
        return View();
    }

    private async Task LoadTrainersAsync(CancellationToken ct)
    {
        ViewBag.Trainers = new SelectList(await service.GetTrainersAsync(ct), "Id", "Name");
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
    {
        await LoadTrainersAsync(ct);
        if (!ModelState.IsValid) return View(model);

        try
        {
            var error = await service.AddAsync(model, ct);
            if (error == null)
            {
                TempData["SuccessMessage"] = "Session added successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", error);
        }
        catch (DbUpdateException ex)
        {
            SaveError(ex);
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await service.GetToUpdateAsync(id, ct);
        if (model == null) return MissingSession();
        if (model.StartDate <= DateTime.Now) return RedirectToAction(nameof(Details), new { id });
        await LoadTrainersAsync(ct);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
    {
        await LoadTrainersAsync(ct);
        if (!ModelState.IsValid) return View(model);

        try
        {
            var error = await service.UpdateAsync(id, model, ct);
            if (error == null)
            {
                TempData["SuccessMessage"] = "Session updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", error);
        }
        catch (DbUpdateException ex)
        {
            SaveError(ex);
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var session = await service.GetDetailsAsync(id, ct);
        if (session == null) return MissingSession();
        if (session.Status != "Upcoming") return RedirectToAction(nameof(Details), new { id });
        return View(session);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        try
        {
            var error = await service.DeleteAsync(id, ct);
            if (error == null) TempData["SuccessMessage"] = "Session deleted successfully.";
            else TempData["ErrorMessage"] = error;
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Could not delete session {Id}", id);
            TempData["ErrorMessage"] = "Could not delete this session. Check linked bookings.";
        }
        return RedirectToAction(nameof(Index));
    }

    private IActionResult MissingSession()
    {
        TempData["ErrorMessage"] = "Session not found.";
        return RedirectToAction(nameof(Index));
    }

    private void SaveError(DbUpdateException ex)
    {
        logger.LogError(ex, "Could not save session");
        ModelState.AddModelError("", "Could not save the session. Check the session details and try again.");
    }
}
