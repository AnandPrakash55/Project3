using System.Net;
using System.Text.Json;
using EMS.Application.Infrastructure;
using EMS.Application.Infrastructure.Exceptions;

namespace EMS.WebAPI.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await HandleAsync(context, ex);
        }
    }

    private static Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, message, errors) = exception switch
        {
            NotFoundException nf => (HttpStatusCode.NotFound, nf.Message, (IReadOnlyList<string>?)null),
            ConflictException ce => (HttpStatusCode.Conflict, ce.Message, (IReadOnlyList<string>?)null),
            ForbiddenException fe => (HttpStatusCode.Forbidden, fe.Message, (IReadOnlyList<string>?)null),
            ArgumentException ae => (HttpStatusCode.BadRequest, ae.Message, (IReadOnlyList<string>?)null),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", (IReadOnlyList<string>?)null)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        var body = JsonSerializer.Serialize(
            ApiResponse<object>.Fail(message, errors),
            JsonOptions);

        return context.Response.WriteAsync(body);
    }
}
