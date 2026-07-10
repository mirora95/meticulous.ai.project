using MudBlazor;

namespace MeticulousErp.Web.Theme;

/// <summary>Provides the shared MudBlazor theme for the application.</summary>
public static class ErpTheme
{
    /// <summary>Gets the configured application theme (light and dark palettes plus typography).</summary>
    public static MudTheme Instance { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#4F46E5",
            Secondary = "#0EA5E9",
            AppbarBackground = "#4F46E5",
            AppbarText = "#FFFFFF",
            Background = "#F4F5FB",
            Surface = "#FFFFFF",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#1F2437",
            Success = "#16A34A",
            Warning = "#F59E0B",
            Error = "#DC2626",
            Info = "#0EA5E9"
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#818CF8",
            Secondary = "#38BDF8",
            AppbarBackground = "#1E1E2F",
            Background = "#15151F",
            Surface = "#1E1E2F",
            DrawerBackground = "#1A1A27"
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "10px",
            DrawerWidthLeft = "260px"
        }
    };
}
