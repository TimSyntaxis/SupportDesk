using SupportDesk.Api.Data;
using SupportDesk.Api.Models;

namespace SupportDesk.Api.Services;

public sealed record TicketChange(Ticket? Ticket, string? Conflict = null);

public sealed class TicketService
{
    private readonly object gate = new();
    private readonly Dictionary<int, Ticket> tickets = [];
    private int nextId = 1;

    public Ticket[] GetAll(TicketStatus? status)
    {
        lock (gate)
        {
            return tickets.Values
                .Where(ticket => status is null || ticket.Status == status)
                .OrderByDescending(ticket => ticket.Id)
                .ToArray();
        }
    }

    public Ticket? GetById(int id)
    {
        lock (gate)
        {
            return tickets.GetValueOrDefault(id);
        }
    }

    public Ticket Create(string title, int categoryId, string description)
    {
        lock (gate)
        {
            var id = nextId++;
            var createdAt = DateTimeOffset.UtcNow;
            var ticket = new Ticket(
                id,
                $"SUP-{createdAt.Year}-{id:D4}",
                title,
                categoryId,
                description,
                "Normal",
                TicketStatus.New,
                TicketCatalog.DispatcherId,
                AssigneeUserId: null,
                createdAt,
                FirstResponseAt: null);
            tickets.Add(id, ticket);
            return ticket;
        }
    }

    public TicketChange Assign(int id, int assigneeUserId) => Update(id, ticket =>
        ticket.Status == TicketStatus.New
            ? new(ticket with { AssigneeUserId = assigneeUserId })
            : new(null, "Назначение доступно только для новых обращений."));

    public TicketChange ChangeStatus(int id, TicketStatus status) => Update(id, ticket =>
        (ticket.Status, status) switch
        {
            (TicketStatus.New, TicketStatus.InProgress) when ticket.AssigneeUserId is null
                => new(null, "Сначала назначьте исполнителя."),
            (TicketStatus.InProgress, TicketStatus.Closed) when ticket.FirstResponseAt is null
                => new(null, "Сначала зафиксируйте первый ответ."),
            (TicketStatus.New, TicketStatus.InProgress or TicketStatus.Cancelled)
                or (TicketStatus.InProgress, TicketStatus.Closed or TicketStatus.Cancelled)
                => new(ticket with { Status = status }),
            (TicketStatus.Closed or TicketStatus.Cancelled, _)
                => new(null, "Переход из конечного статуса запрещён."),
            _ => new(null, "Переход между этими статусами запрещён.")
        });

    public TicketChange RecordFirstResponse(int id) => Update(id, ticket =>
        ticket.Status == TicketStatus.InProgress
            ? new(ticket with { FirstResponseAt = ticket.FirstResponseAt ?? DateTimeOffset.UtcNow })
            : new(null, "Первый ответ фиксируется по обращению в работе."));

    private TicketChange Update(int id, Func<Ticket, TicketChange> apply)
    {
        lock (gate)
        {
            if (!tickets.TryGetValue(id, out var ticket))
            {
                return new(null);
            }

            var change = apply(ticket);
            if (change.Ticket is { } updated)
            {
                tickets[id] = updated;
            }
            return change;
        }
    }
}
