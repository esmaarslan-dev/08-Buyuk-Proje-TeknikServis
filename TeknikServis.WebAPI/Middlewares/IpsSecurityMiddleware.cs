using System.Collections.Concurrent;

namespace TeknikServis.WebAPI.Middlewares;

public class IpsSecurityMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly ConcurrentDictionary<string, (int Count, DateTime WindowStart)> _requestTracker = new();

    public IpsSecurityMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string queryString = context.Request.QueryString.Value?.ToLower() ?? string.Empty;

        if (queryString.Contains("<script>") || queryString.Contains("drop table") || queryString.Contains("union select"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { message = "IPS Güvenlik Engeli: Zararlı istek tespit edildi." });
            return;
        }

        var now = DateTime.UtcNow;
        var entry = _requestTracker.AddOrUpdate(clientIp,
            _ => (1, now),
            (_, old) => (now - old.WindowStart).TotalMinutes >= 1 ? (1, now) : (old.Count + 1, old.WindowStart));

        if (entry.Count > 60)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            await context.Response.WriteAsJsonAsync(new { message = "Çok fazla istek gönderdiniz. Lütfen 1 dakika bekleyin." });
            return;
        }

        await _next(context);
    }
}
