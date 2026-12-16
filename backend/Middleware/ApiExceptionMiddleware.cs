using Microsoft.AspNetCore.Mvc.Controllers;

namespace SupportDesk.Api.Middleware;

public sealed class ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
{
    internal static readonly object TicketCategoryKey = new();

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception) when (!context.Response.HasStarted && !context.RequestAborted.IsCancellationRequested)
        {
            var operation = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>()?.ActionName
                ?? "Request";
            var categoryId = context.Items[TicketCategoryKey];
            var ticketId = context.Request.RouteValues["id"];

            logger.LogError(
                "{Operation} failed. categoryId={CategoryId}, ticketId={TicketId}, error={ErrorType}",
                operation, categoryId, ticketId, exception.GetType().Name);

            context.Response.Clear();
            await Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Сервер не смог обработать запрос.").ExecuteAsync(context);
        }
    }
}
