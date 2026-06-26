using System.ComponentModel.DataAnnotations;

namespace APBD10.ViewModels;

public sealed class LoginViewModel
{
    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Haslo")]
    public string Password { get; set; } = string.Empty;
}
