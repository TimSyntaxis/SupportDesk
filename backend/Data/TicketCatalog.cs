namespace SupportDesk.Api.Data;

internal static class TicketCatalog
{
    public const int DispatcherId = 2;

    public static bool ContainsCategory(int id) => id is 1 or 2 or 3;

    public static bool ContainsSpecialist(int id) => id is 5 or 6;
}
