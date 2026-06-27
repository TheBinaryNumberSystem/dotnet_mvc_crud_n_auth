using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PassengerManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Tools;
using Microsoft.EntityFrameworkCore.SqlServer;
using PassengerManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;

namespace PassengerManagementSystem.Controllers
{
    [Authorize]
  public class PassengerController : Controller
{
    private readonly ApplicationDbContext _context;

    public PassengerController(ApplicationDbContext context)
    {
        _context = context;
    }


/*---------------- READ OPERATION --------------------- */
// this is to get the ui page for displaying all passengers
    [HttpGet]
    public IActionResult Index()
    {
        var passengers = _context.Passengers.ToList();

        return View(passengers);
    }


/*---------------- DELETE OPERATION ----------------------*/
    // no ui page, directly delete from the home page

    // post to delete a record
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var passenger = _context.Passengers.Find(id);
        if (passenger == null)
        {
            return NotFound();
        }

        _context.Passengers.Remove(passenger);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }



/*---------------- UPDATE OPERATION --------------------- */

//this is to get the ui page for updating a passenger
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var passenger = _context.Passengers.Find(id);
        if (passenger == null)
        {
            return NotFound();
        }

        return View(passenger);
    }

// this is to post the data to the database for updating a passenger
    [HttpPost]
    public IActionResult Edit(Passenger passenger)
    {
        if (ModelState.IsValid)
        {
            _context.Passengers.Update(passenger);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(passenger);
    }


/*---------------- CREATE OPERATION --------------------- */

// this is to get the ui page for creating a new passenger
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

// this is to post the data to the database for creating a new passenger
    [HttpPost]
    public IActionResult Create(Passenger passenger)
    {
        if (ModelState.IsValid)
        {
            _context.Passengers.Add(passenger);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(passenger);
    }
}
}


