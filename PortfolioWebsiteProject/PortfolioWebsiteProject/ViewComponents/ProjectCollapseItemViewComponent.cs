using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class ProjectCollapseItemViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(ProjectCardViewModel model)
    {
        return View(model);
    }
}
