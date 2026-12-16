namespace SupportDesk.Api.Auth;

internal static class TicketRoles
{
    public const string Dispatcher = "Dispatcher";
    public const string Specialist = "SupportSpecialist";
    public const string Supervisor = "Supervisor";
    public const string Operators = Dispatcher + "," + Specialist;
    public const string Readers = Operators + "," + Supervisor;
}
