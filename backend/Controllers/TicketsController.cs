using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportDesk.Api.Auth;
using SupportDesk.Api.Dtos;
using SupportDesk.Api.Middleware;
using SupportDesk.Api.Models;
using SupportDesk.Api.Services;

namespace SupportDesk.Api.Controllers;

[ApiController]
[Authorize(Roles = TicketRoles.Readers)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
[Route("api/tickets")]
public sealed class TicketsController(TicketService tickets) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

    private int? SpecialistId => User.IsInRole(TicketRoles.Specialist) ? UserId : null;

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketResponse[]>> GetTickets([FromQuery] string? status, CancellationToken cancellationToken)
    {
        TicketStatus? filter = null;
        if (status is not null || Request.Query.ContainsKey("status"))
        {
            if (!TryParseStatus(status, out var parsed))
            {
                return InvalidStatus();
            }
            filter = parsed;
        }

        var result = await tickets.GetAllAsync(filter, SpecialistId, cancellationToken);
        return Ok(result.Select(TicketResponse.From).ToArray());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketResponse>> GetTicket(int id, CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return NotFound();
        }
        return SpecialistId is { } specialistId && ticket.AssigneeUserId != specialistId
            ? Forbidden("Обращение доступно назначенному специалисту.")
            : Ok(TicketResponse.From(ticket));
    }

    [HttpPost]
    [Authorize(Roles = TicketRoles.Dispatcher)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TicketResponse>> CreateTicket(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        HttpContext.Items[ApiExceptionMiddleware.TicketCategoryKey] = request.CategoryId;
        if (!await tickets.CategoryExistsAsync(request.CategoryId, cancellationToken))
        {
            ModelState.AddModelError("categoryId", "Выберите существующую категорию.");
            return ValidationProblem(ModelState);
        }

        var ticket = await tickets.CreateAsync(request.Title!.Trim(), request.CategoryId, request.Description!.Trim(), UserId, cancellationToken);
        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, TicketResponse.From(ticket));
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = TicketRoles.Dispatcher)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> AssignTicket(int id, AssignTicketRequest request, CancellationToken cancellationToken)
    {
        if (!await tickets.SpecialistExistsAsync(request.AssigneeUserId, cancellationToken))
        {
            ModelState.AddModelError("assigneeUserId", "Выберите зарегистрированного специалиста.");
            return ValidationProblem(ModelState);
        }

        return RespondToChange(await tickets.AssignAsync(id, request.AssigneeUserId, cancellationToken));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = TicketRoles.Operators)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> ChangeTicketStatus(int id, ChangeTicketStatusRequest request, CancellationToken cancellationToken)
    {
        if (!TryParseStatus(request.Status, out var status))
        {
            return InvalidStatus();
        }
        var specialistId = SpecialistId;
        if (specialistId is null && status != TicketStatus.Cancelled)
        {
            return Forbidden("В работу обращение берёт и закрывает назначенный специалист.");
        }

        return RespondToChange(await tickets.ChangeStatusAsync(id, status, specialistId, cancellationToken));
    }

    [HttpPut("{id:int}/first-response")]
    [Authorize(Roles = TicketRoles.Specialist)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> RecordFirstResponse(int id, CancellationToken cancellationToken) =>
        RespondToChange(await tickets.RecordFirstResponseAsync(id, UserId, cancellationToken));

    private ActionResult RespondToChange(TicketChange change)
    {
        if (change.Forbidden is { } forbidden)
        {
            return Forbidden(forbidden);
        }
        if (change.Conflict is { } conflict)
        {
            return Conflict(new { error = conflict });
        }
        return change.Ticket is { } ticket ? Ok(TicketResponse.From(ticket)) : NotFound();
    }

    private ObjectResult Forbidden(string error) => StatusCode(StatusCodes.Status403Forbidden, new { error });

    private ActionResult InvalidStatus()
    {
        ModelState.AddModelError("status", "Укажите статус New, InProgress, Closed или Cancelled.");
        return ValidationProblem(ModelState);
    }

    private static bool TryParseStatus(string? value, out TicketStatus status) =>
        Enum.TryParse(value, out status) && Enum.IsDefined(status) && value == status.ToString();
}
