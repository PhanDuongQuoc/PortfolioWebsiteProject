using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class ProjectCardViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(ProjectCardViewModel model)
    {
        return View(model);
    }
}
