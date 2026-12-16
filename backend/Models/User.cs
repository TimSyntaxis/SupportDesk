namespace SupportDesk.Api.Models;

public sealed record User(int Id, string Login, string DisplayName, string Role, string? PasswordHash);
