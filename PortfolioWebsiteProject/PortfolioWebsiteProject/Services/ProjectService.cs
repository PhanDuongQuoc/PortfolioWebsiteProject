using PortfolioWebsiteProject.Models;
using PortfolioWebsiteProject.Models.ViewModels;
using PortfolioWebsiteProject.Repositories.Interfaces;
using PortfolioWebsiteProject.Services.Interfaces;

namespace PortfolioWebsiteProject.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectsPageViewModel> GetProjectsPageAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _projectRepository.GetAllAsync(cancellationToken);
        var cards = entities.Select(MapToCard).ToList();

        return new ProjectsPageViewModel
        {
            Projects = cards,
            TotalCount = cards.Count
        };
    }

    private static ProjectCardViewModel MapToCard(Project project)
    {
        var technologies = string.IsNullOrWhiteSpace(project.Technologies)
            ? Array.Empty<string>()
            : project.Technologies
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return new ProjectCardViewModel
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description ?? string.Empty,
            ThumbnailUrl = project.ThumbnailUrl ?? string.Empty,
            DemoUrl = project.DemoUrl,
            GithubUrl = project.GithubUrl,
            Technologies = technologies,
            Status = project.Status ?? "Completed",
            IsFeatured = project.IsFeatured ?? false,
            AuthorName = project.User?.FullName ?? project.User?.Username ?? string.Empty,
            CreatedAt = project.CreatedAt
        };
    }
}
