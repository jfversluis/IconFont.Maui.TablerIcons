using Microsoft.Maui.Hosting;

namespace IconFont.Maui.TablerIcons;

public static partial class IconFontBuilderExtensions
{
    /// <summary>
    /// Registers all Tabler Icons font styles (Regular, Filled, Light, Thin).
    /// </summary>
    public static MauiAppBuilder UseTablerIcons(this MauiAppBuilder builder)
    {
        builder.ConfigureFonts(fonts =>
        {
            foreach (var cfg in IconFontConfigs.All)
            {
                fonts.AddFont(cfg.FontFile, cfg.FontAlias);
            }
        });
        return builder;
    }

    // Called by generated per-font helpers (UseTablerIcons, etc.)
    internal static MauiAppBuilder UseIconFont(this MauiAppBuilder builder, string fontClass)
    {
        var cfg = System.Array.Find(IconFontConfigs.All, x => x.ClassName == fontClass);
        if (cfg is not null)
        {
            builder.ConfigureFonts(fonts => fonts.AddFont(cfg.FontFile, cfg.FontAlias));
        }
        return builder;
    }
}
