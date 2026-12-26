namespace PortfolioWebsiteProject.Models.ViewModels;

public class NavbarViewModel
{
    public string ActiveController { get; set; } = "Home";
    public bool IsAuthenticated { get; set; }
    public string? DisplayName { get; set; }
}
