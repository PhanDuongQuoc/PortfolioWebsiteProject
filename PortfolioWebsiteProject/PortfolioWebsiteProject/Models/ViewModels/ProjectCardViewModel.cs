namespace PortfolioWebsiteProject.Models.ViewModels;

public class ProjectCardViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string? DemoUrl { get; set; }
    public string? GithubUrl { get; set; }
    public IReadOnlyList<string> Technologies { get; set; } = Array.Empty<string>();
    public string Status { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
}
