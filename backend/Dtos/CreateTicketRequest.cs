using System.ComponentModel.DataAnnotations;

namespace SupportDesk.Api.Dtos;

public sealed record CreateTicketRequest(string? Title, int CategoryId, string? Description) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Title?.Trim().EnumerateRunes().Count() is not (>= 5 and <= 80) || Title.Contains('\0'))
        {
            yield return new ValidationResult("Заголовок должен содержать от 5 до 80 символов.", ["title"]);
        }

        if (CategoryId <= 0)
        {
            yield return new ValidationResult("Выберите существующую категорию.", ["categoryId"]);
        }

        if (Description?.Trim().EnumerateRunes().Count() is not (>= 10 and <= 500) || Description.Contains('\0'))
        {
            yield return new ValidationResult("Описание должно содержать от 10 до 500 символов.", ["description"]);
        }
    }
}
