using System.ComponentModel.DataAnnotations;

namespace APBD10.Models;

public sealed class UserNote
{
    public int Id { get; set; }

    public int AppUserId { get; set; }

    [MaxLength(120)]
    public required string Title { get; set; }

    [MaxLength(2000)]
    public required string Content { get; set; }

    public DateTime CreatedAt { get; set; }

    public AppUser? AppUser { get; set; }
}
