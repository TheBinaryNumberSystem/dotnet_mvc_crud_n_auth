using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show all students.
        public IActionResult Index()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        // Shows the empty form.
        public IActionResult Create() { 
            return View();
        }

        // Save above form's data into database.
        [HttpPost]
        public IActionResult Create(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();

            return RedirectToAction("Index");

        }

        // it displays the form with existing data of the student to be edited - in the edit page
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // after editing the form, this action will save the updated data into database
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // DELETE OPERATION
        [HttpPost]
        public IActionResult Delete(int id) { 
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();


            return RedirectToAction("Index");
        }
    }
}
