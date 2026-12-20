using Microsoft.AspNetCore.Mvc;
using SupportDesk.Api.Models;
using SupportDesk.Api.Services;

namespace SupportDesk.Api.Controllers;

[ApiController]
public sealed class SystemController(IApplicationInfoService applicationInfo) : ControllerBase
{
    [HttpGet("/info")]
    public ActionResult<ApplicationInfo> GetInfo() => Ok(applicationInfo.GetInfo());
}
