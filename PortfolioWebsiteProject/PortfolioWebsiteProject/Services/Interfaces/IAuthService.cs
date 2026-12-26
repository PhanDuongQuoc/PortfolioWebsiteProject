using PortfolioWebsiteProject.Models.ViewModels;

namespace PortfolioWebsiteProject.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResultViewModel> LoginAsync(LoginViewModel model, CancellationToken cancellationToken = default);
    Task<AuthResultViewModel> RegisterAsync(RegisterViewModel model, CancellationToken cancellationToken = default);
}
