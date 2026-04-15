using Microsoft.AspNetCore.Mvc;
using RutaSeguraRD.Data;

namespace RutaSeguraRD.Controllers;

public class SafetyTipsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SafetyTipsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var tips = _context.SafetyTips
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        return View(tips);
    }
}
