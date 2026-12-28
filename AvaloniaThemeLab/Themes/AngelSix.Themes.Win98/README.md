# AngelSix.Themes.Win98

A pixel-authentic Windows 98 Avalonia 12 theme derived from `AngelSix.Themes.Default` and built on `AngelSix.ThemeEngine`.

## Usage

Replace `<DefaultTheme />` with `<Win98Theme />` in `App.axaml`:

```xml
<Application xmlns:win98="using:AngelSix.Themes.Win98">
    <Application.Styles>
        <win98:Win98Theme />
    </Application.Styles>
</Application>
```

## Included Chrome Widgets

- `Win98WindowFrame`: Classic raised window chrome with active/inactive horizontal blue gradient title bar and Minimize/Maximize/Close bevel buttons.
- `Win98StatusBar` / `Win98StatusPane`: Sunken multi-pane Windows 98 status bar.
- `Win98Bevel.Kind`: Attached property for `Raised`, `Sunken`, `Window`, and `StatusField` 3D bevel borders.
