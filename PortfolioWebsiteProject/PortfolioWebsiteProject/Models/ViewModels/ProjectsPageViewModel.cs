namespace PortfolioWebsiteProject.Models.ViewModels;

public class ProjectsPageViewModel
{
    public IReadOnlyList<ProjectCardViewModel> Projects { get; set; } = Array.Empty<ProjectCardViewModel>();
    public string? SearchQuery { get; set; }
    public bool OnlyFeatured { get; set; }
    public int TotalCount { get; set; }
}
