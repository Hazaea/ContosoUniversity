using System.Diagnostics;
using ContosoUniversity.Data;
using Microsoft.AspNetCore.Mvc;
using ContosoUniversity.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Controllers;

public class HomeController : Controller
{
    private readonly SchoolContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(SchoolContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeIndexViewModel
        {
            StudentCount = await _context.Students.CountAsync(),
            CourseCount = await _context.Courses.CountAsync(),
            EnrollmentCount = await _context.Enrollments.CountAsync(),
            RecentStudents = await _context.Students.AsNoTracking()
                .OrderByDescending(student => student.EnrollmentDate)
                .ThenBy(student => student.LastName)
                .Take(4)
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
