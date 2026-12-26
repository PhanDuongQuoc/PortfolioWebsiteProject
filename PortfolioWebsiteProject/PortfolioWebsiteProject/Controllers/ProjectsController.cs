using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models;
using PortfolioWebsiteProject.Services.Interfaces;

namespace PortfolioWebsiteProject.Controllers;

public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet("/Projects")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var model = await _projectService.GetProjectsPageAsync(cancellationToken);
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
