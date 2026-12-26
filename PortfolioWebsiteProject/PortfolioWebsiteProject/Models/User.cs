using System;
using System.Collections.Generic;

namespace PortfolioWebsiteProject.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
