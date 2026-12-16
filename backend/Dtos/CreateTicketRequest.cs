using System.ComponentModel.DataAnnotations;
using SupportDesk.Api.Data;

namespace SupportDesk.Api.Dtos;

public sealed record CreateTicketRequest(string? Title, int CategoryId, string? Description) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Title?.Trim().Length is not (>= 5 and <= 80))
        {
            yield return new ValidationResult("Заголовок должен содержать от 5 до 80 символов.", ["title"]);
        }

        if (!TicketCatalog.ContainsCategory(CategoryId))
        {
            yield return new ValidationResult("Выберите существующую категорию.", ["categoryId"]);
        }

        if (Description?.Trim().Length is not (>= 10 and <= 500))
        {
            yield return new ValidationResult("Описание должно содержать от 10 до 500 символов.", ["description"]);
        }
    }
}
