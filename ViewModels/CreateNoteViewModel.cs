using System.ComponentModel.DataAnnotations;

namespace APBD10.ViewModels;

public sealed class CreateNoteViewModel
{
    [Required]
    [MaxLength(120)]
    [Display(Name = "Tytul")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    [Display(Name = "Tresc")]
    public string Content { get; set; } = string.Empty;
}
