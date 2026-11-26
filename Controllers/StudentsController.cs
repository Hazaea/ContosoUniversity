using ContosoUniversity.Data;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Controllers;

public class StudentsController : Controller
{
    private readonly SchoolContext _context;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(SchoolContext context, ILogger<StudentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["StudentCount"] = await _context.Students.CountAsync();
        ViewData["CourseCount"] = await _context.Courses.CountAsync();
        ViewData["EnrollmentCount"] = await _context.Enrollments.CountAsync();

        var students = await _context.Students
            .AsNoTracking()
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstMidName)
            .ToListAsync();

        return View(students);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .Include(item => item.Enrollments)
                .ThenInclude(enrollment => enrollment.Course)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.ID == id.Value);

        return student is null ? NotFound() : View(student);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("EnrollmentDate,FirstMidName,LastName")] Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        try
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Unable to create a student record.");
            ModelState.AddModelError(string.Empty,
                "Unable to save changes. Try again, and if the problem persists, contact the administrator.");
            return View(student);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students.FindAsync(id.Value);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(item => item.ID == id.Value);
        if (student is null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync(
            student,
            string.Empty,
            item => item.FirstMidName,
            item => item.LastName,
            item => item.EnrollmentDate))
        {
            try
            {
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException exception)
            {
                _logger.LogError(exception, "Unable to update student record {StudentId}.", id.Value);
                ModelState.AddModelError(string.Empty,
                    "Unable to save changes. Try again, and if the problem persists, contact the administrator.");
            }
        }

        return View(student);
    }

    public async Task<IActionResult> Delete(int? id, bool? saveChangesError = false)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(item => item.ID == id.Value);

        if (student is null)
        {
            return NotFound();
        }

        if (saveChangesError.GetValueOrDefault())
        {
            ViewData["ErrorMessage"] =
                "Delete failed. Try again, and if the problem persists, contact the administrator.";
        }

        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null)
        {
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Unable to delete student record {StudentId}.", id);
            return RedirectToAction(nameof(Delete), new { id, saveChangesError = true });
        }
    }
}
