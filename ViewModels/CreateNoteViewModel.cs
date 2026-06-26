using System.ComponentModel.DataAnnotations;

namespace APBD10.ViewModels;

public sealed class CreateNoteViewModel : IValidatableObject
{
    [Required]
    [MaxLength(120)]
    [Display(Name = "Tytul")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    [Display(Name = "Tresc")]
    public string Content { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            yield return new ValidationResult(
                "Tytul nie moze byc pusty.",
                [nameof(Title)]);
        }

        if (string.IsNullOrWhiteSpace(Content))
        {
            yield return new ValidationResult(
                "Tresc nie moze byc pusta.",
                [nameof(Content)]);
        }
    }
}
