using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class ProjectCollapseItemViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(ProjectCardViewModel model, bool isExpanded = false)
    {
        ViewBag.IsExpanded = isExpanded;
        return View(model);
    }
}
