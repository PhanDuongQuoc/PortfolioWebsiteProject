using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class NavbarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var activeController = ViewContext.RouteData.Values["controller"]?.ToString() ?? "Home";
        var isAuthenticated = HttpContext.User.Identity?.IsAuthenticated ?? false;
        var displayName = HttpContext.User.Identity?.Name;

        return View(new NavbarViewModel
        {
            ActiveController = activeController,
            IsAuthenticated = isAuthenticated,
            DisplayName = displayName
        });
    }
}
