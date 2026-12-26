using Microsoft.AspNetCore.Mvc;
using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.ViewComponents;

public class BrandLogoViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(string variant = "dark", bool showLabel = true)
    {
        return View(new BrandLogoViewModel
        {
            Variant = variant,
            ShowLabel = showLabel
        });
    }
}
