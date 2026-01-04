using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System.Linq;

namespace StudentManagementSystem.Controllers
{
    // Login zaroori hai
    [Authorize]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Courses List
        // SuperAdmin aur Admin dono dekh sakte hain
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Index()
        {
            return View(_context.Courses.ToList());
        }

        // GET: Create Page
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create Logic
        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create(Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Courses.Add(course);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Edit Page
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Edit(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // POST: Edit Logic
        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Edit(Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Courses.Update(course);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Delete Page (Sirf SuperAdmin)
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Delete(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // POST: Delete Logic
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = _context.Courses.Find(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}