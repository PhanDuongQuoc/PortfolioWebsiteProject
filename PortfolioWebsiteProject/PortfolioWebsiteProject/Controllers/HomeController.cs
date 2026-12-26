using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models;
using PortfolioWebsiteProject.Services.Interfaces;

namespace PortfolioWebsiteProject.Controllers;

public class HomeController : Controller
{
    private readonly IProjectService _projectService;

    public HomeController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet("/Home")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await _projectService.GetHomePageAsync(cancellationToken);
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
