using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class ProjectGridViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(IReadOnlyList<ProjectCardViewModel> projects, string title = "My Projects", string subtitle = "Some of the projects I've worked on")
    {
        ViewBag.SectionTitle = title;
        ViewBag.SectionSubtitle = subtitle;
        return View(projects);
    }
}
