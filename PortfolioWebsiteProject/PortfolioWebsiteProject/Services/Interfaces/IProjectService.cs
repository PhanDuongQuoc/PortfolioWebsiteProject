using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.Services.Interfaces;

public interface IProjectService
{
    Task<ProjectsPageViewModel> GetProjectsPageAsync(CancellationToken cancellationToken = default);
}
