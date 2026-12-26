using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class AccountBarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var isAuthenticated = HttpContext.User.Identity?.IsAuthenticated ?? false;
        var displayName = HttpContext.User.Identity?.Name;

        return View(new AccountBarViewModel
        {
            IsAuthenticated = isAuthenticated,
            DisplayName = displayName
        });
    }
}
