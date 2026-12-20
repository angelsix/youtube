# AngelSix.Themes.Pencil

A warm paper-and-ink Avalonia 12 theme derived from [AngelSix.Themes.Default](https://www.nuget.org/packages/AngelSix.Themes.Default) and built on [AngelSix.ThemeEngine](https://www.nuget.org/packages/AngelSix.ThemeEngine). It bundles DM Sans and Fraunces typefaces, hand-drawn icons, paper shadows, and light and dark palettes from one token class, `PencilTheme`.

## Use it

```bash
dotnet add package AngelSix.Themes.Pencil
```

In `App.axaml`, add `PencilTheme` in place of `FluentTheme` or `DefaultTheme`:

```xml
<Application.Styles>
    <PencilTheme />
</Application.Styles>
```

## Make it yours

`PencilTheme` is unsealed so you can subclass it and override any token or palette value:

```csharp
using AngelSix.ThemeEngine;
using AngelSix.Themes.Pencil;
using Avalonia.Media;

[Theme(FallbackHue = "Neutral")]
public partial class CustomPencilTheme : PencilTheme
{
    public override Color HeadingInk => Color.Parse("#2B4C7E");
}
```

```xml
<Application.Styles>
    <local:CustomPencilTheme />
</Application.Styles>
```

## Fonts and licensing

The theme package is licensed under the MIT License. Bundled DM Sans and Fraunces fonts are licensed under the SIL Open Font License 1.1; their license files are included in the package under `Fonts/`.
