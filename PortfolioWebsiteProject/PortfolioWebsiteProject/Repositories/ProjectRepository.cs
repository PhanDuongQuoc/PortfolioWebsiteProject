using Microsoft.EntityFrameworkCore;
using PortfolioWebsiteProject.Data;
using PortfolioWebsiteProject.Models;
using PortfolioWebsiteProject.Repositories.Interfaces;

namespace PortfolioWebsiteProject.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .AsNoTracking()
            .Include(p => p.User)
            .OrderByDescending(p => p.IsFeatured == true)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> SearchAsync(string? keyword, bool onlyFeatured, CancellationToken cancellationToken = default)
    {
        var query = _context.Projects
            .AsNoTracking()
            .Include(p => p.User)
            .AsQueryable();

        if (onlyFeatured)
        {
            query = query.Where(p => p.IsFeatured == true);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim().ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(term) ||
                (p.Description != null && p.Description.ToLower().Contains(term)) ||
                (p.Technologies != null && p.Technologies.ToLower().Contains(term)));
        }

        return await query
            .OrderByDescending(p => p.IsFeatured == true)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .AsNoTracking()
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
