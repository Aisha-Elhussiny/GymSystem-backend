using GymSystem_backend.Models;
using GymSystem_backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymSystem_backend.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        
        private readonly ILogger<HomeController> _Logger;
        private readonly IAnalyticalService analyticalService;

        public HomeController( ILogger<HomeController> logger,
            IAnalyticalService analyticalService)
        {
            _Logger = logger;
            this.analyticalService = analyticalService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await analyticalService.GetAnalyticalDataAsync(ct);
            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
