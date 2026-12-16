using System.ComponentModel.DataAnnotations;
using SupportDesk.Api.Data;

namespace SupportDesk.Api.Dtos;

public sealed record AssignTicketRequest(int AssigneeUserId) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!TicketCatalog.ContainsSpecialist(AssigneeUserId))
        {
            yield return new ValidationResult("Выберите зарегистрированного специалиста.", ["assigneeUserId"]);
        }
    }
}
