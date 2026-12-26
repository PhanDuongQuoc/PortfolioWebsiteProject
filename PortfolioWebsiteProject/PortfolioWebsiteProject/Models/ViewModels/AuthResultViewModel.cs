namespace PortfolioWebsiteProject.Models.ViewModels;

public class AuthResultViewModel
{
    public bool Succeeded { get; set; }
    public string? ErrorMessage { get; set; }
    public User? User { get; set; }

    public static AuthResultViewModel Success(User user) => new()
    {
        Succeeded = true,
        User = user
    };

    public static AuthResultViewModel Failure(string message) => new()
    {
        Succeeded = false,
        ErrorMessage = message
    };
}
