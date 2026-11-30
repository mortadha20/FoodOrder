using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Shared;

public sealed class PrixPositifAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) =>
        value is decimal prix && prix > 0
            ? ValidationResult.Success
            : new ValidationResult("Le prix doit être strictement positif.");
}
