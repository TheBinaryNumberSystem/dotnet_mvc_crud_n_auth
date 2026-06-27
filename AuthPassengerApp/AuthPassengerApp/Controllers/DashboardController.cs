using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthPassengerApp.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {

        public IActionResult Index()
        {
            ViewBag.Role = User.FindFirst(ClaimTypes.Role)?.Value;
            return View();
        }

    }
}
