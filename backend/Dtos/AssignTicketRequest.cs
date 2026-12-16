using System.ComponentModel.DataAnnotations;

namespace SupportDesk.Api.Dtos;

public sealed record AssignTicketRequest(int AssigneeUserId) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AssigneeUserId <= 0)
        {
            yield return new ValidationResult("Выберите зарегистрированного специалиста.", ["assigneeUserId"]);
        }
    }
}
