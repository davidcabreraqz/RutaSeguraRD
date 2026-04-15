using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RutaSeguraRD.Models;
using RutaSeguraRD.Services;

namespace RutaSeguraRD.Controllers;

[Authorize]
public class GuideController : Controller
{
    private readonly GeminiRouteAssistantService _geminiService;

    public GuideController(GeminiRouteAssistantService geminiService)
    {
        _geminiService = geminiService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = new RouteAssistantRequest();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(RouteAssistantRequest model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _geminiService.GenerateRouteGuideAsync(model);
        ViewBag.Result = result;

        return View(model);
    }
}
