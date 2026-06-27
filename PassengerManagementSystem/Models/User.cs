using System.ComponentModel.DataAnnotations;

public class User
{
    public int Id { get; set; }

[Required]
    public string Name { get; set; } = string.Empty;

[Required]
[EmailAddress]
    public string Email { get; set; } = string.Empty;

[Required]
    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = "Passenger";   
}