using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Dropdown ke liye zaroori hai
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // List
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Index()
        {
            // Include zaroori hai taakay Student aur Course ka naam dikhe
            var enrollments = _context.Enrollments.Include(e => e.Student).Include(e => e.Course);
            return View(enrollments.ToList());
        }

        // Create
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create()
        {
            // Dropdown ka data View ko bhej rahay hain
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name");
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Title");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create(Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            // Agar error aye to Dropdown wapas bharo
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", enrollment.StudentId);
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Title", enrollment.CourseId);
            return View(enrollment);
        }

        // Delete (Only SuperAdmin)
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Delete(int id)
        {
            var enrollment = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefault(m => m.Id == id);

            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}