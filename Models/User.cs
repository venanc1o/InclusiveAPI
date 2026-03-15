namespace InclusiveCode.API.Models;

public class User
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;

    public string? GithubId { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Provider { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}