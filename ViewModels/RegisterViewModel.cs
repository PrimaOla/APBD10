using System.ComponentModel.DataAnnotations;

namespace APBD10.ViewModels;

public sealed class RegisterViewModel
{
    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [DataType(DataType.Password)]
    [Display(Name = "Haslo")]
    public string Password { get; set; } = string.Empty;
}
