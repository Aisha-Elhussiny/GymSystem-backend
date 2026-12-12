using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend.Controllers;

[AutoValidateAntiforgeryToken]
public class TrainerController : Controller
{
    private readonly ITrainerService service;
    private readonly ILogger<TrainerController> logger;

    public TrainerController(ITrainerService service, ILogger<TrainerController> logger)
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
        var trainer = await service.GetDetailsAsync(id, ct);
        if (trainer == null) return MissingTrainer();
        return View(trainer);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateTrainerViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
    {
        if (model.DateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(model.DateOfBirth), "Choose a date in the past.");

        if (!ModelState.IsValid) return View(model);

        try
        {
            var error = await service.AddAsync(model, ct);
            if (error == null)
            {
                TempData["SuccessMessage"] = "Trainer added successfully.";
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
        if (model == null) return MissingTrainer();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
    {
        var original = await service.GetToUpdateAsync(id, ct);
        if (original == null) return MissingTrainer();
        model.Name = original.Name;
        ModelState.Remove(nameof(model.Name));
        if (!ModelState.IsValid) return View(model);

        try
        {
            var error = await service.UpdateAsync(id, model, ct);
            if (error == null)
            {
                TempData["SuccessMessage"] = "Trainer updated successfully.";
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
        var trainer = await service.GetDetailsAsync(id, ct);
        if (trainer == null) return MissingTrainer();
        return View(trainer);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        try
        {
            var error = await service.DeleteAsync(id, ct);
            if (error == null) TempData["SuccessMessage"] = "Trainer deleted successfully.";
            else TempData["ErrorMessage"] = error;
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Could not delete trainer {Id}", id);
            TempData["ErrorMessage"] = "Could not delete this trainer. Check linked sessions.";
        }
        return RedirectToAction(nameof(Index));
    }

    private IActionResult MissingTrainer()
    {
        TempData["ErrorMessage"] = "Trainer not found.";
        return RedirectToAction(nameof(Index));
    }

    private void SaveError(DbUpdateException ex)
    {
        logger.LogError(ex, "Could not save trainer");
        ModelState.AddModelError("", "Could not save the trainer. Check email and phone and try again.");
    }
}
