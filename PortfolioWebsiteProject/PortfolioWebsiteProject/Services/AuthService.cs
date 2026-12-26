using Microsoft.AspNetCore.Identity;
using PortfolioWebsiteProject.Models;
using PortfolioWebsiteProject.Models.ViewModels;
using PortfolioWebsiteProject.Repositories.Interfaces;
using PortfolioWebsiteProject.Services.Interfaces;

namespace PortfolioWebsiteProject.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResultViewModel> LoginAsync(LoginViewModel model, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(model.Email, cancellationToken);
        if (user is null)
        {
            return AuthResultViewModel.Failure("Invalid email or password.");
        }

        if (!VerifyPassword(user, model.Password))
        {
            return AuthResultViewModel.Failure("Invalid email or password.");
        }

        return AuthResultViewModel.Success(user);
    }

    public async Task<AuthResultViewModel> RegisterAsync(RegisterViewModel model, CancellationToken cancellationToken = default)
    {
        var email = model.Email.Trim().ToLowerInvariant();
        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            return AuthResultViewModel.Failure("Email is already registered.");
        }

        var username = await GenerateUniqueUsernameAsync(email, cancellationToken);
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = model.FullName.Trim(),
            Email = email,
            Username = username,
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        var created = await _userRepository.CreateAsync(user, cancellationToken);
        return AuthResultViewModel.Success(created);
    }

    private bool VerifyPassword(User user, string providedPassword)
    {
        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            return false;
        }

        try
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, providedPassword);
            if (result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded)
            {
                return true;
            }
        }
        catch (FormatException)
        {
        }

        return string.Equals(user.PasswordHash, providedPassword, StringComparison.Ordinal);
    }

    private async Task<string> GenerateUniqueUsernameAsync(string email, CancellationToken cancellationToken)
    {
        var baseName = email.Split('@')[0];
        var candidate = baseName;
        var suffix = 1;

        while (await _userRepository.ExistsByUsernameAsync(candidate, cancellationToken))
        {
            candidate = $"{baseName}{suffix}";
            suffix++;
        }

        return candidate;
    }
}
