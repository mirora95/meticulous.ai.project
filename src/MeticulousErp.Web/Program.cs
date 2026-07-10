using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using MeticulousErp.Application;
using MeticulousErp.Infrastructure;
using MeticulousErp.Infrastructure.Persistence;
using MeticulousErp.Web.Authentication;
using MeticulousErp.Web.Components;
using MeticulousErp.Web.Configuration;
using MeticulousErp.Web.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MudBlazor.Services;

namespace MeticulousErp.Web;

/// <summary>The application entry point and composition root.</summary>
[SuppressMessage("Design", "CA1052:Static holder types should be Static or NotInheritable",
    Justification = "Program is referenced as a type by the Blazor Router and integration tests.")]
public class Program
{
    /// <summary>Configures services and the HTTP request pipeline, then runs the application.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>A task that completes when the host shuts down.</returns>
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Razor components with interactive server render mode.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        // MudBlazor UI services (dialogs, snackbars, etc.).
        builder.Services.AddMudServices();

        // Application and infrastructure layers (Clean Architecture).
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        // Strongly-typed options.
        builder.Services.Configure<DemoAuthOptions>(builder.Configuration.GetSection(DemoAuthOptions.SectionName));
        builder.Services.Configure<MeticulousOptions>(builder.Configuration.GetSection(MeticulousOptions.SectionName));
        builder.Services.PostConfigure<MeticulousOptions>(options =>
            options.IsProductionEnvironment = builder.Environment.IsProduction());

        // Cookie authentication for the demo login, plus Blazor cascading auth state.
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "MeticulousErp.Auth";
                options.LoginPath = "/login";
                options.LogoutPath = "/account/logout";
                options.AccessDeniedPath = "/login";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
            });
        builder.Services.AddAuthorization();
        builder.Services.AddCascadingAuthenticationState();

        // Global exception handling with RFC 7807 problem details.
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        // Health checks, including a database connectivity probe.
        builder.Services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("database");

        var app = builder.Build();

        // Ensure the SQLite database exists and is seeded before serving traffic.
        await MeticulousErp.Infrastructure.DependencyInjection.InitializeDatabaseAsync(app.Services);

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler();
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapHealthChecks("/health");
        MapAccountEndpoints(app);
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        await app.RunAsync();
    }

    /// <summary>Maps the sign-in and sign-out endpoints used by the demo cookie authentication.</summary>
    private static void MapAccountEndpoints(WebApplication app)
    {
        // Sign in via a native browser form POST. Antiforgery is disabled on this demo endpoint so the
        // form works from an interactively-rendered page; a production app would use Identity + a token.
        app.MapPost("/account/login", async (
            HttpContext http,
            [FromForm] string username,
            [FromForm] string password,
            [FromForm] string? returnUrl,
            IOptions<DemoAuthOptions> options) =>
        {
            var demo = options.Value;
            var valid = string.Equals(username?.Trim(), demo.Username, StringComparison.OrdinalIgnoreCase)
                && string.Equals(password, demo.Password, StringComparison.Ordinal);

            if (!valid)
            {
                var back = string.IsNullOrWhiteSpace(returnUrl)
                    ? "/login?error=1"
                    : $"/login?error=1&returnUrl={Uri.EscapeDataString(returnUrl)}";
                return Results.Redirect(back);
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, demo.Username),
                new Claim(ClaimTypes.GivenName, demo.DisplayName),
                new Claim(ClaimTypes.Role, "Administrator")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            var target = !string.IsNullOrWhiteSpace(returnUrl) && Uri.IsWellFormedUriString(returnUrl, UriKind.Relative)
                ? returnUrl
                : "/";
            return Results.Redirect(target);
        }).DisableAntiforgery();

        // Sign out and return to the login screen.
        app.MapGet("/account/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        });
    }
}
