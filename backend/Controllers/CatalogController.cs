using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Auth;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;

namespace SupportDesk.Api.Controllers;

public sealed record SpecialistResponse(int Id, string DisplayName);

[ApiController]
[Authorize(Roles = TicketRoles.Readers)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
[Route("api")]
public sealed class CatalogController(AppDbContext db) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<Category[]>> GetCategories(CancellationToken cancellationToken) =>
        Ok(await db.Categories.AsNoTracking().OrderBy(category => category.Id).ToArrayAsync(cancellationToken));

    [HttpGet("specialists")]
    [Authorize(Roles = TicketRoles.Dispatcher)]
    public async Task<ActionResult<SpecialistResponse[]>> GetSpecialists(CancellationToken cancellationToken) =>
        Ok(await db.Users.AsNoTracking()
            .Where(user => user.Role == TicketRoles.Specialist)
            .OrderBy(user => user.DisplayName)
            .ThenBy(user => user.Id)
            .Select(user => new SpecialistResponse(user.Id, user.DisplayName))
            .ToArrayAsync(cancellationToken));
}
