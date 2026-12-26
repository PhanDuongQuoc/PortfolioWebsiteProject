namespace PortfolioWebsiteProject.Models.ViewModels;

public class ProjectsPageViewModel
{
    public IReadOnlyList<ProjectCardViewModel> Projects { get; set; } = Array.Empty<ProjectCardViewModel>();
    public int TotalCount { get; set; }
}
