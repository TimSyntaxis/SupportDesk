namespace SupportDesk.Api.Models;

public enum TicketStatus
{
    New,
    InProgress,
    Closed,
    Cancelled
}

public sealed record Ticket(
    int Id,
    string Number,
    string Title,
    int CategoryId,
    string Description,
    string Priority,
    TicketStatus Status,
    int CreatedByUserId,
    int? AssigneeUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? FirstResponseAt);
