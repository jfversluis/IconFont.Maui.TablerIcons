using System.Collections.ObjectModel;
using System.Reflection;
using IconFont.Maui.TablerIcons;

namespace IconFont.Maui.TablerIcons.Sample.ViewModels;

public class IconGlyph
{
    public required string Glyph { get; init; }
    public required string Identifier { get; init; }
    public required string XamlIdentifier { get; init; }
    public required string FontFamily { get; init; }
}

public class IconsViewModel
{
    private static readonly HashSet<string> SkipFields = new() { "FontFamily" };

    public ObservableCollection<IconGlyph> Icons { get; } = new();

    public IconsViewModel(string? fontClass = null)
    {
        var asm = typeof(TablerIcons).Assembly;
        foreach (var cfg in IconFontConfigs.All)
        {
            if (fontClass is not null && !string.Equals(cfg.ClassName, fontClass, StringComparison.Ordinal))
                continue;

            var matchingTypes = asm.GetTypes()
                .Where(t => t.IsAbstract && t.IsSealed
                    && t.Namespace == cfg.Namespace
                    && t.Name.StartsWith(cfg.ClassName, StringComparison.Ordinal))
                .OrderBy(t => t.Name, StringComparer.Ordinal);

            foreach (var type in matchingTypes)
            {
                AddIcons(type, cfg.FontAlias, type.Name);
            }
        }
    }

    private void AddIcons(Type type, string fontFamily, string identifierPrefix)
    {
        var fields = type.GetFields(BindingFlags.Public | BindingFlags.Static);
        foreach (var field in fields)
        {
            if (field.FieldType != typeof(string)) continue;
            if (SkipFields.Contains(field.Name)) continue;
            var glyph = field.GetValue(null) as string;
            if (string.IsNullOrEmpty(glyph)) continue;
            Icons.Add(new IconGlyph
            {
                Glyph = glyph!,
                FontFamily = fontFamily,
                Identifier = $"{identifierPrefix}.{field.Name}",
                XamlIdentifier = $"icons:{identifierPrefix}.{field.Name}"
            });
        }
    }
}
