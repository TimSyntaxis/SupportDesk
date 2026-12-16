using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;

namespace SupportDesk.Api.Auth;

internal static class LabAccounts
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        (string Login, string Key)[] accounts =
        [
            (TicketCatalog.DispatcherLogin, "LabPasswords:Dispatcher"),
            (TicketCatalog.SpecialistLogin, "LabPasswords:Specialist"),
            (TicketCatalog.OnCallLogin, "LabPasswords:OnCall"),
            (TicketCatalog.SupervisorLogin, "LabPasswords:Supervisor")
        ];

        await using var transaction = await db.Database.BeginTransactionAsync();
        foreach (var (login, key) in accounts)
        {
            var user = await db.Users.AsNoTracking().SingleAsync(user => user.Login == login);
            if (user.PasswordHash is not null)
            {
                continue;
            }

            var password = configuration[key];
            if (string.IsNullOrWhiteSpace(password) || password.Length is < 12 or > 128)
            {
                throw new InvalidOperationException($"Set {key} to a local password of 12–128 characters.");
            }

            var hash = hasher.HashPassword(user, password);
            await db.Users.Where(candidate => candidate.Id == user.Id && candidate.PasswordHash == null)
                .ExecuteUpdateAsync(update => update.SetProperty(candidate => candidate.PasswordHash, hash));
        }
        await transaction.CommitAsync();
    }
}
