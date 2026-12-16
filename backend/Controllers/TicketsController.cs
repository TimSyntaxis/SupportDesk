using Microsoft.AspNetCore.Mvc;
using SupportDesk.Api.Dtos;
using SupportDesk.Api.Middleware;
using SupportDesk.Api.Models;
using SupportDesk.Api.Services;

namespace SupportDesk.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public sealed class TicketsController(TicketService tickets) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TicketResponse[]> GetTickets([FromQuery] string? status)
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

        return Ok(tickets.GetAll(filter).Select(TicketResponse.From).ToArray());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TicketResponse> GetTicket(int id)
    {
        var ticket = tickets.GetById(id);
        return ticket is null ? NotFound() : Ok(TicketResponse.From(ticket));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<TicketResponse> CreateTicket(CreateTicketRequest request)
    {
        HttpContext.Items[ApiExceptionMiddleware.TicketCategoryKey] = request.CategoryId;
        var ticket = tickets.Create(request.Title!.Trim(), request.CategoryId, request.Description!.Trim());
        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, TicketResponse.From(ticket));
    }

    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<TicketResponse> AssignTicket(int id, AssignTicketRequest request) =>
        RespondToChange(tickets.Assign(id, request.AssigneeUserId));

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<TicketResponse> ChangeTicketStatus(int id, ChangeTicketStatusRequest request)
    {
        if (!TryParseStatus(request.Status, out var status))
        {
            return InvalidStatus();
        }
        return RespondToChange(tickets.ChangeStatus(id, status));
    }

    [HttpPut("{id:int}/first-response")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<TicketResponse> RecordFirstResponse(int id) =>
        RespondToChange(tickets.RecordFirstResponse(id));

    private ActionResult RespondToChange(TicketChange change)
    {
        if (change.Conflict is { } conflict)
        {
            return Conflict(new { error = conflict });
        }
        return change.Ticket is { } ticket ? Ok(TicketResponse.From(ticket)) : NotFound();
    }

    private ActionResult InvalidStatus()
    {
        ModelState.AddModelError("status", "Укажите статус New, InProgress, Closed или Cancelled.");
        return ValidationProblem(ModelState);
    }

    private static bool TryParseStatus(string? value, out TicketStatus status) =>
        Enum.TryParse(value, out status) && Enum.IsDefined(status) && value == status.ToString();
}
