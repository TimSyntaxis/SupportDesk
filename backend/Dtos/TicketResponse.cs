using SupportDesk.Api.Models;

namespace SupportDesk.Api.Dtos;

public sealed record TicketResponse(
    int Id,
    string Number,
    string Title,
    int CategoryId,
    string Description,
    string Priority,
    string Status,
    int CreatedByUserId,
    int? AssigneeUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? FirstResponseAt)
{
    public static TicketResponse From(Ticket ticket) => new(
        ticket.Id,
        ticket.Number,
        ticket.Title,
        ticket.CategoryId,
        ticket.Description,
        ticket.Priority,
        ticket.Status.ToString(),
        ticket.CreatedByUserId,
        ticket.AssigneeUserId,
        ticket.CreatedAt,
        ticket.FirstResponseAt);
}
