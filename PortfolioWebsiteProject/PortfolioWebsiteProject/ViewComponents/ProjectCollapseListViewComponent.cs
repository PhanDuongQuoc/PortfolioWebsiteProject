using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class ProjectCollapseListViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(IReadOnlyList<ProjectCardViewModel> projects)
    {
        return View(projects);
    }
}
