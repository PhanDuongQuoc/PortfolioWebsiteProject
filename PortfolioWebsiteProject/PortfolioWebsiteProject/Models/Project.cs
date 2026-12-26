using System;
using System.Collections.Generic;

namespace PortfolioWebsiteProject.Models;

public partial class Project
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? ThumbnailUrl { get; set; }

    public string? DemoUrl { get; set; }

    public string? GithubUrl { get; set; }

    public string? Technologies { get; set; }

    public string? Status { get; set; }

    public bool? IsFeatured { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
