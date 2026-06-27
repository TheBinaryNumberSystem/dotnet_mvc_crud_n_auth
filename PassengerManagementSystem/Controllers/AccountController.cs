using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PassengerManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Tools;
using Microsoft.EntityFrameworkCore.SqlServer;
using PassengerManagementSystem.Data;
using PassengerManagementSystem.ViewModels;
using BCrypt.Net;
using System.Security.Cryptography.X509Certificates;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Threading.Tasks;

namespace PassengerManagementSystem.Controllers
{
  public class AccountController : Controller
  {
    // injecting ApplicationDbContext to access the database
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
      _context = context;     
    }

/*---------------- LOGOUT ------------------*/
[HttpPost]
public async Task<IActionResult> Logout()
    {
      await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
      return RedirectToAction("Login");
    }

/*---------------- LOGIN ------------------*/
[HttpGet]
public IActionResult Login()
    {
      return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      var user = _context.Users.FirstOrDefault(u => u.Email == model.Email);

      if (user == null)
      {
        ModelState.AddModelError("Email", "User not found!");
        return View(model);
      }

      bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
    model.Password,
    user.Password
    );
      if (!isPasswordValid)
      {
        ModelState.AddModelError("Password", "Invalid password!");
        return View(model);
      }

      var claims = new List<Claim>
      {
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role),
      };

      var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

      var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

      await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

      return RedirectToAction("Index", "Passenger");

    }

/*---------------- REGISTRATION ------------------*/
    // this is to get the ui page for registering a new user
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
      {
        return View(model);
      }

      // check if the email is already registered
      if (_context.Users.Any(u => u.Email == model.Email))
      {
        ModelState.AddModelError("Email", "Email is already registered.");
        return View(model);
      }

        if (ModelState.IsValid)
        {
            // create a new user object
            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password), // hash the password before storing it
                Role = model.Role
            };

            // add the user to the database
            _context.Users.Add(user);
            _context.SaveChanges();

            // redirect to the login page after successful registration
            return RedirectToAction("Login");
        }

        // if the model state is not valid, return the view with validation errors
        return View(model);
    }
  }
}
