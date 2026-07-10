namespace MeticulousErp.Web.Authentication;

/// <summary>
/// Configuration for the built-in demo login, bound from the <c>DemoAuth</c> configuration section.
/// In a real application this would be replaced by ASP.NET Core Identity or an external provider.
/// </summary>
public sealed class DemoAuthOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "DemoAuth";

    /// <summary>Gets or sets the demo username.</summary>
    public string Username { get; set; } = "admin";

    /// <summary>Gets or sets the demo password.</summary>
    public string Password { get; set; } = "admin123";

    /// <summary>Gets or sets the display name shown once signed in.</summary>
    public string DisplayName { get; set; } = "Demo Administrator";
}
