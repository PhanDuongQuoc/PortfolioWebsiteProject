using PortfolioWebsiteProject.Models;

namespace PortfolioWebsiteProject.Repositories.Interfaces;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> SearchAsync(string? keyword, bool onlyFeatured, CancellationToken cancellationToken = default);
    Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
