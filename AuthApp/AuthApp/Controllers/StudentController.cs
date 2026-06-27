using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        public IActionResult Dashboard()
        {
            return Content("Student dashboard");
        }
    }
}
