# 0026 Promote Win98 and System 7 reusable helpers into ThemeEngine and Default theme

Status: Accepted
Date: 2026-12-29

## Context

AngelSix.Themes.Win98, AngelSix.Themes.System7, and their showcase apps accumulated general-purpose visual and interaction utilities: App.SwapThemeStyle in both showcases, Win98Bevel.HoverOpenSubmenuProperty, Win98Button.RightClickCommandProperty, Win98Button.RightClickCommandParameterProperty, Win98TextBox, Win98TextBox.WordWrapProperty, unsafe tiled pixel-pattern loops, inset bevel shadow builders, and segmented progress quantization.

## Decision

Extract engine-level primitives (PatternBrushes, BevelShadows, PixelArt, and ThemeContext.SwitchTo/SwapThemeStyle) into AngelSix.ThemeEngine 3.2.19 and shared interaction/chrome controls (MenuBehavior, PointerCommands, ProgressBarBehavior, TextBoxBehavior, StatusPane) into AngelSix.Themes.Default. Remove the superseded theme-specific and showcase-local APIs (App.SwapThemeStyle, Win98Bevel.HoverOpenSubmenuProperty, Win98Button.RightClickCommandProperty, Win98Button.RightClickCommandParameterProperty, Win98TextBox, Win98TextBox.WordWrapProperty) and migrate all themes and showcases onto the shared primitives.

## Alternatives considered

Keep duplicate helper implementations inside each theme and showcase app, or leave deprecated shim properties on Win98 types indefinitely.

## Consequences

Every theme and app now shares GPU-cached pattern brushes, scaled bevel shadows, nearest-neighbor PixelArt rendering, atomic live theme switching, hover-open submenus, right/middle-click MVVM commands, quantized progress bars, TextBox word-wrap, and theme-skinnable StatusPane controls with zero duplicated unsafe code.
