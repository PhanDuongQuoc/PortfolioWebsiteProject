using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Services.Interfaces;

namespace PortfolioWebsiteProject.Controllers;

public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    public async Task<IActionResult> Index(string? q, bool featured = false, CancellationToken cancellationToken = default)
    {
        var model = await _projectService.GetProjectsPageAsync(q, featured, cancellationToken);
        return View(model);
    }
}
