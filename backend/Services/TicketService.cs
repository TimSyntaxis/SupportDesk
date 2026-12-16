using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Auth;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;

namespace SupportDesk.Api.Services;

public sealed record TicketChange(Ticket? Ticket, string? Conflict = null, string? Forbidden = null);

public sealed class TicketService(AppDbContext db)
{
    public Task<Ticket[]> GetAllAsync(TicketStatus? status, int? specialistId, CancellationToken cancellationToken)
    {
        var query = db.Tickets.AsNoTracking();
        if (status is { } filter)
        {
            query = query.Where(ticket => ticket.Status == filter);
        }
        if (specialistId is { } assigneeId)
        {
            query = query.Where(ticket => ticket.AssigneeUserId == assigneeId);
        }
        return query.OrderByDescending(ticket => ticket.Id).ToArrayAsync(cancellationToken);
    }

    public Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Tickets.AsNoTracking().SingleOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);

    public Task<bool> CategoryExistsAsync(int id, CancellationToken cancellationToken) =>
        db.Categories.AnyAsync(category => category.Id == id, cancellationToken);

    public Task<bool> SpecialistExistsAsync(int id, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(user => user.Id == id && user.Role == TicketRoles.Specialist, cancellationToken);

    public async Task<Ticket> CreateAsync(string title, int categoryId, string description, int authorId,
        CancellationToken cancellationToken)
    {
        // The ticket number includes the database ID, so reserve it before inserting the row.
        var id = await db.Database
            .SqlQueryRaw<int>("SELECT nextval(pg_get_serial_sequence('tickets', 'id'))::integer AS \"Value\"")
            .SingleAsync(cancellationToken);
        var createdAt = UtcNow();
        var ticket = new Ticket(
            id,
            $"SUP-{createdAt.Year}-{id:D4}",
            title,
            categoryId,
            description,
            "Normal",
            TicketStatus.New,
            authorId,
            AssigneeUserId: null,
            createdAt,
            FirstResponseAt: null);
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public Task<TicketChange> AssignAsync(int id, int assigneeUserId, CancellationToken cancellationToken) => UpdateAsync(id, ticket =>
        ticket.Status == TicketStatus.New
            ? new(ticket with { AssigneeUserId = assigneeUserId })
            : new(null, "Назначение доступно только для новых обращений."), cancellationToken);

    public Task<TicketChange> ChangeStatusAsync(int id, TicketStatus status, int? specialistId,
        CancellationToken cancellationToken) => UpdateAsync(id, ticket =>
        (ticket.Status, status) switch
        {
            (TicketStatus.New, TicketStatus.Cancelled) when specialistId is not null
                => new(null, Forbidden: "Новое обращение может отменить диспетчер."),
            (TicketStatus.InProgress, TicketStatus.Cancelled) when specialistId is null
                => new(null, Forbidden: "Обращение в работе может отменить назначенный специалист."),
            (TicketStatus.InProgress, TicketStatus.Closed) when ticket.FirstResponseAt is null
                => new(null, "Сначала зафиксируйте первый ответ."),
            (TicketStatus.New, TicketStatus.InProgress or TicketStatus.Cancelled)
                or (TicketStatus.InProgress, TicketStatus.Closed or TicketStatus.Cancelled)
                => new(ticket with { Status = status }),
            (TicketStatus.Closed or TicketStatus.Cancelled, _)
                => new(null, "Переход из конечного статуса запрещён."),
            _ => new(null, "Переход между этими статусами запрещён.")
        }, cancellationToken, specialistId);

    public Task<TicketChange> RecordFirstResponseAsync(int id, int specialistId, CancellationToken cancellationToken) => UpdateAsync(id, ticket =>
    {
        if (ticket.Status != TicketStatus.InProgress)
        {
            return new(null, "Первый ответ фиксируется по обращению в работе.");
        }

        var now = UtcNow();
        var firstResponseAt = ticket.FirstResponseAt ?? (now < ticket.CreatedAt ? ticket.CreatedAt : now);
        return new(ticket with { FirstResponseAt = firstResponseAt });
    }, cancellationToken, specialistId);

    private async Task<TicketChange> UpdateAsync(int id, Func<Ticket, TicketChange> apply,
        CancellationToken cancellationToken, int? specialistId = null)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var ticket = await db.Tickets
            .FromSql($"SELECT * FROM tickets WHERE id = {id} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
        if (ticket is null)
        {
            return new(null);
        }
        if (specialistId is { } assigneeId && ticket.AssigneeUserId != assigneeId)
        {
            return new(null, Forbidden: "Действие доступно назначенному специалисту.");
        }

        var change = apply(ticket);
        if (change.Ticket is { } updated && updated != ticket)
        {
            db.Entry(ticket).CurrentValues.SetValues(updated);
            await db.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return change;
    }

    private static DateTimeOffset UtcNow()
    {
        var now = DateTimeOffset.UtcNow;
        return now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));
    }
}
