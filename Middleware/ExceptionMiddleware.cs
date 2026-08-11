using System.Net;
using System.Text.Json;
using RoomsBooking.Exceptions;

namespace RoomsBooking.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Необроблена помилка в системі: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (status, message) = ex switch
        {
            RoomNotFoundException e       => (HttpStatusCode.NotFound, e.Message),
            BookingNotFoundException e    => (HttpStatusCode.NotFound, e.Message),
            BookingConflictException e    => (HttpStatusCode.Conflict, e.Message),
            InvalidBookingException e     => (HttpStatusCode.BadRequest, e.Message),
            InvalidOperationException e   => (HttpStatusCode.Conflict, e.Message),
            _                             => (HttpStatusCode.InternalServerError, "Внутрішня помилка сервера.")
        };

        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            status = (int)status,
            error = message,
            timestamp = DateTime.UtcNow
        },
        new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
