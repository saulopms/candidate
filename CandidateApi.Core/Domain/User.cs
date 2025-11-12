namespace CandidateApi.Core.Domain;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!; // plain for demo (don't do this in production)
    public string Role { get; set; } = "User";
}