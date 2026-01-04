using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Ye zaroori hai
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Index
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Index()
        {
            return View(_context.Students.ToList());
        }

        // GET: Create
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Edit
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: Edit (CONCURRENCY LOGIC YAHAN HAI)
        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Agar Student database se delete ho chuka hai
                    if (!_context.Students.Any(e => e.Id == student.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        // Agar Student kisi aur ne edit kar diya hai
                        ModelState.AddModelError("", "WARNING: Record modified by another user! Refresh and try again.");

                        // Database se fresh values la kar user ko dikhayen (Optional)
                        var freshStudent = _context.Students.AsNoTracking().FirstOrDefault(s => s.Id == id);
                        if (freshStudent != null)
                        {
                            // Hum purana RowVersion wapas bhej rahay hain taakay user nayi values dekh sake
                            student.RowVersion = freshStudent.RowVersion;
                            ModelState.AddModelError("", $"Current Database Name: {freshStudent.Name}, Email: {freshStudent.Email}");
                        }
                        return View(student);
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Delete
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}