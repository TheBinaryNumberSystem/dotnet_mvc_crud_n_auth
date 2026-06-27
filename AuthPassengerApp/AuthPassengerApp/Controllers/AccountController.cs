using AuthPassengerApp.Data;
using AuthPassengerApp.Models;
using AuthPassengerApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AuthPassengerApp.Controllers
{
    public class AccountController : Controller
    {
        // Injects the database context so this controller can interact with the database.
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }


        // for accessing the login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // for actual login with db's validation, it will check if the user exists and if the password is correct
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModels models)
        {
            var user = _context.Users.FirstOrDefault(u => u.email == models.email);

            if (user == null)
            {
                return Content("User not found!");
            }

            //var isPasswordValid = user.password == models.password;
            var isPasswordValid = BCrypt.Net.BCrypt.Verify(models.password, 
                user.password); // Verify the hashed password

            if (!isPasswordValid)
            {
                return Content("Invalid password!");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.name),
                new Claim(ClaimTypes.Email, user.email),
                new Claim(ClaimTypes.Role, user.role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Dashboard");
        }


        // for accessing the register page
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // for registering a new user with the database
        [HttpPost]
        public IActionResult Register(RegisterViewModels models)
        {
            if (!ModelState.IsValid)
            {
                return View(models);
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.email == models.email);
            if (existingUser != null)
            {
                ModelState.AddModelError("email", "Email is already in use.");
                return View(models);
            }

            var user = new User
            {
                name = models.name,
                email = models.email,
                //password = models.password,
                password = BCrypt.Net.BCrypt.HashPassword(models.password), // Hash the password before storing it
                role = models.role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }


        // for logging out the user by clearing the authentication cookie
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
}
}