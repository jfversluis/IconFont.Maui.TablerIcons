[![NuGet](https://img.shields.io/nuget/v/IconFont.Maui.TablerIcons.svg?label=NuGet)](https://www.nuget.org/packages/IconFont.Maui.TablerIcons)

# IconFont.Maui.TablerIcons

`IconFont.Maui.TablerIcons` ships all four [Tabler Icons](https://github.com/tabler/tabler-icons) TTF icon fonts for .NET MAUI:

| Font | File | Class |
|------|------|-------|
| Regular | `tabler-icons.ttf` | `TablerIconsRegular` |
| Filled | `tabler-icons-filled.ttf` | `TablerIconsFilled` |
| Light | `tabler-icons-300.ttf` | `TablerIconsLight` |
| Thin | `tabler-icons-200.ttf` | `TablerIconsThin` |

It registers the fonts across supported targets when you call `UseTablerIcons()` (or individual helpers) and exposes strongly-typed glyph constants to simplify XAML and C# usage.

## ✨ Features
- ⚙️ **One-line setup**: call `builder.UseTablerIcons()` to register all fonts, or per-font helpers like `UseTablerIconsRegular()`, `UseTablerIconsFilled()`, etc.
- 🔤 **Strongly-typed glyphs** via flat classes: `TablerIconsRegular.Home`, `TablerIconsFilled.Heart`, etc.
- 🧰 **Helper APIs**: `TablerIcons.Create()` for `FontImageSource`
- 📱 **Supported targets**: Android, iOS, Mac Catalyst, Windows, and `net10.0` (for unit test projects and other .NET MAUI backends)

## 📦 Install
```bash
dotnet add package IconFont.Maui.TablerIcons
```

## 🚀 Getting Started

### Register
```csharp
var builder = MauiApp.CreateBuilder()
    .UseMauiApp<App>()
    .UseTablerIcons(); // registers all four font styles
```

Or register individual fonts:
```csharp
builder.UseTablerIconsRegular();  // Regular only
builder.UseTablerIconsFilled();   // Filled only
builder.UseTablerIconsLight();    // Light only
builder.UseTablerIconsThin();     // Thin only
```

### XAML usage
```xaml
xmlns:icons="clr-namespace:IconFont.Maui.TablerIcons;assembly=IconFont.Maui.TablerIcons"

<FontImageSource Glyph="{x:Static icons:TablerIconsRegular.Home}"
                 FontFamily="{x:Static icons:TablerIconsRegular.FontFamily}"
                 Color="#2563EB"
                 Size="32" />
```

### C# usage
```csharp
using IconFont.Maui.TablerIcons;

// Create a FontImageSource for any glyph
var source = TablerIcons.Create(TablerIconsRegular.Home, Colors.Orange, 32);
```

> **Tip:** Glyph names follow the upstream font. If the font adds/changes glyphs, updating the font file and rebuilding regenerates this API.

## 📋 Styles & Glyphs
The source generator emits flat top-level classes for XAML `{x:Static}` compatibility:

| Class | Example |
|-------|---------|
| `TablerIconsRegular` | `TablerIconsRegular.Home` |
| `TablerIconsFilled` | `TablerIconsFilled.Heart` |
| `TablerIconsLight` | `TablerIconsLight.Star` |
| `TablerIconsThin` | `TablerIconsThin.Settings` |

## 🧩 Platforms
| Platform | Minimum |
|----------|---------|
| Android  | 21+     |
| iOS      | 15+     |
| macOS    | 12+     |
| Windows  | 10 1809 |

## 📄 License
- **Library:** MIT
- **Font:** MIT (see [license](https://github.com/tabler/tabler-icons/blob/main/LICENSE))

## 🙏 Attribution
- Upstream font: MIT © Paweł Kuna
- This project is not affiliated with or endorsed by Tabler.
