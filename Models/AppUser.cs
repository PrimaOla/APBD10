using System.ComponentModel.DataAnnotations;

namespace APBD10.Models;

public sealed class AppUser
{
    public int Id { get; set; }

    [MaxLength(320)]
    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    [MaxLength(32)]
    public required string Role { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<UserNote> Notes { get; } = new List<UserNote>();
}
