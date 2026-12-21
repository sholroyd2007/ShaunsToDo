using Microsoft.AspNetCore.Identity;
using ShaunsToDo.Services;

namespace ShaunsToDo.Middleware;

public class FirstRunAdminSetupMiddleware(RequestDelegate next)
{
    private static readonly string[] AllowedPrefixes =
    [
        "/SetupAdmin",
        "/css",
        "/js",
        "/lib",
        "/favicon.ico",
        "/_framework"
    ];

    private static readonly string[] StaticExtensions =
    [
        ".css", ".js", ".map", ".ico", ".png", ".jpg", ".svg", ".woff", ".woff2"
    ];

    public async Task InvokeAsync(
        HttpContext context,
        UserManager<IdentityUser> userManager,
        AdminSetupService adminSetupService)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        if (AllowedPrefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) ||
            StaticExtensions.Any(ext => path.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
        {
            await next(context);
            return;
        }

        if (await adminSetupService.IsAdminSetupRequiredAsync(userManager))
        {
            context.Response.Redirect("/SetupAdmin");
            return;
        }

        await next(context);
    }
}
