using Microsoft.AspNetCore.Mvc;

namespace GymSystem_backend.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
