using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.Services.Interfaces;

public interface IProjectService
{
    Task<HomeViewModel> GetHomePageAsync(CancellationToken cancellationToken = default);
    Task<ProjectsPageViewModel> GetProjectsPageAsync(string? searchQuery, bool onlyFeatured, CancellationToken cancellationToken = default);
}
