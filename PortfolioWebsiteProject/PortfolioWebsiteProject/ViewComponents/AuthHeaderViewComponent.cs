using Microsoft.AspNetCore.Mvc;

namespace PortfolioWebsiteProject.ViewComponents;

public class AuthHeaderViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
