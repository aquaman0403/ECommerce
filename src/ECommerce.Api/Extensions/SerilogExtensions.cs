using Serilog;
using Serilog.Events;

namespace ECommerce.Api.Extensions;

public static class SerilogExtensions
{
    public static void UseCustomSerilogRequestLogging(this IApplicationBuilder app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            options.GetLevel = (httpContext, _, ex) =>
            {
                var path = httpContext.Request.Path.Value ?? "";
                if (path.StartsWith("/swagger") ||
                    path.StartsWith("/favicon") ||
                    path.StartsWith("/_framework") ||
                    path.StartsWith("/css") ||
                    path.StartsWith("/js") ||
                    path == "/")
                {
                    return LogEventLevel.Debug;
                }

                return ex != null ? LogEventLevel.Error : LogEventLevel.Information;
            };
        });
    }
}