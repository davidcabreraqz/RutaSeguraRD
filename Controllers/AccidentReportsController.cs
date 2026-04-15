using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RutaSeguraRD.Data;
using RutaSeguraRD.Models;
using System.Globalization;
using System.Security.Claims;

namespace RutaSeguraRD.Controllers;

[Authorize]
public class AccidentReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccidentReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        var reports = _context.AccidentReports
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        ViewBag.LastAccidentLocation = HttpContext.Session.GetString("LastAccidentLocation");
        ViewBag.LastAccidentDate = HttpContext.Session.GetString("LastAccidentDate");

        return View(reports);
    }

    [AllowAnonymous]
    public IActionResult Public()
    {
        var reports = _context.AccidentReports
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        return View(reports);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new AccidentReport
        {
            AccidentDateTime = DateTime.Now
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AccidentReport model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        model.CreatedAt = DateTime.UtcNow;

        _context.AccidentReports.Add(model);
        _context.SaveChanges();

        var cultura = new CultureInfo("es-DO");

        HttpContext.Session.SetString("LastAccidentLocation", model.Location);
        HttpContext.Session.SetString(
            "LastAccidentDate",
            model.AccidentDateTime.ToString("dddd dd 'de' MMMM yyyy 'a las' hh:mm tt", cultura));

        return RedirectToAction(nameof(Index));
    }
}
