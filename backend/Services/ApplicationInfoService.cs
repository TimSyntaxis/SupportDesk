using SupportDesk.Api.Models;

namespace SupportDesk.Api.Services;

public sealed class ApplicationInfoService(IHostEnvironment environment) : IApplicationInfoService
{
    public ApplicationInfo GetInfo() => new("SupportDesk", environment.EnvironmentName, "ЛР7");
}
