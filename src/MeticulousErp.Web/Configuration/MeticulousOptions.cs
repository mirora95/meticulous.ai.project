namespace MeticulousErp.Web.Configuration;

/// <summary>
/// Strongly-typed configuration for the Meticulous AI recorder, bound from the
/// <c>Meticulous</c> configuration section.
/// </summary>
public sealed class MeticulousOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Meticulous";

    /// <summary>
    /// Gets or sets a value indicating whether the Meticulous recorder snippet should be injected.
    /// Should be enabled only for the Testing environment and disabled in Production.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>Gets or sets the Meticulous project identifier (recording token).</summary>
    public string ProjectId { get; set; } = string.Empty;

    /// <summary>Gets or sets the URL of the Meticulous recorder script. Configurable for flexibility.</summary>
    public string ScriptUrl { get; set; } = "https://snippet.meticulous.ai/v1/meticulous.js";

    /// <summary>
    /// Gets or sets a value indicating whether the current environment is a production environment.
    /// Meticulous uses this flag to avoid recording real end-user sessions.
    /// </summary>
    public bool IsProductionEnvironment { get; set; }

    /// <summary>
    /// Gets a value indicating whether the recorder can actually be rendered
    /// (it must be both enabled and configured with a project id).
    /// </summary>
    public bool CanRender => Enabled && !string.IsNullOrWhiteSpace(ProjectId);
}
