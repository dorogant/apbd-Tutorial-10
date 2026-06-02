namespace Tutorial10.Models;

public class AppUser
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
