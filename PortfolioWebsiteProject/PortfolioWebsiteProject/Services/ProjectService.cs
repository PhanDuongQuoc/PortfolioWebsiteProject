using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using PortfolioWebsiteProject.Models;
using PortfolioWebsiteProject.Models.ViewModels;
using PortfolioWebsiteProject.Repositories.Interfaces;
using PortfolioWebsiteProject.Services.Interfaces;

namespace PortfolioWebsiteProject.Services;

public class ProjectService : IProjectService
{
    private const string DefaultThumbnail = "/images/project-placeholder.svg";
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly IProjectRepository _projectRepository;
    private readonly IWebHostEnvironment _environment;

    public ProjectService(IProjectRepository projectRepository, IWebHostEnvironment environment)
    {
        _projectRepository = projectRepository;
        _environment = environment;
    }

    public async Task<HomeViewModel> GetHomePageAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _projectRepository.GetAllAsync(cancellationToken);
        var cards = entities.Select(MapToCard).ToList();

        return new HomeViewModel
        {
            Projects = cards,
            TotalCount = cards.Count
        };
    }

    public async Task<ProjectsPageViewModel> GetProjectsPageAsync(string? searchQuery, bool onlyFeatured, CancellationToken cancellationToken = default)
    {
        var entities = await _projectRepository.SearchAsync(searchQuery, onlyFeatured, cancellationToken);
        var cards = entities.Select(MapToCard).ToList();

        return new ProjectsPageViewModel
        {
            Projects = cards,
            SearchQuery = searchQuery,
            OnlyFeatured = onlyFeatured,
            TotalCount = cards.Count
        };
    }

    private ProjectCardViewModel MapToCard(Project project)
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
            ThumbnailUrl = ResolveThumbnailUrl(project),
            DemoUrl = project.DemoUrl,
            GithubUrl = project.GithubUrl,
            Technologies = technologies,
            Status = project.Status ?? "Completed",
            IsFeatured = project.IsFeatured ?? false,
            AuthorName = project.User?.FullName ?? project.User?.Username ?? string.Empty,
            CreatedAt = project.CreatedAt
        };
    }

    private string ResolveThumbnailUrl(Project project)
    {
        if (!string.IsNullOrWhiteSpace(project.ThumbnailUrl))
        {
            return project.ThumbnailUrl;
        }

        var slug = ToSlug(project.Title);
        if (string.IsNullOrEmpty(slug) || string.IsNullOrEmpty(_environment.WebRootPath))
        {
            return DefaultThumbnail;
        }

        var imagesDir = Path.Combine(_environment.WebRootPath, "images");
        foreach (var ext in ImageExtensions)
        {
            var fileName = $"{slug}{ext}";
            if (File.Exists(Path.Combine(imagesDir, fileName)))
            {
                return $"/images/{fileName}";
            }
        }

        return DefaultThumbnail;
    }

    private static string ToSlug(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();
        return Regex.Replace(normalized, @"[^a-z0-9]+", "-").Trim('-');
    }
}
