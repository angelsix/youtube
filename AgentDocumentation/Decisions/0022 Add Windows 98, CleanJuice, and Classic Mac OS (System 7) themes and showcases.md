# 0022 Add Windows 98, CleanJuice, and Classic Mac OS (System 7) themes and showcases

Status: Accepted
Date: 2026-12-28

## Context

Luke requested three new ThemeEngine themes and dedicated showcase apps proving the engine's range across pixel-authentic Windows 98, CleanJuice hardware-charging UI, and Classic Mac OS System 7.

## Decision

Add three new theme library projects (AvaloniaThemeLab/Themes/AngelSix.Themes.Win98/AngelSix.Themes.Win98.csproj, AvaloniaThemeLab/Themes/AngelSix.Themes.CleanJuice/AngelSix.Themes.CleanJuice.csproj, AvaloniaThemeLab/Themes/AngelSix.Themes.System7/AngelSix.Themes.System7.csproj) and three dedicated showcase apps (AvaloniaThemeLab/Examples/AvaloniaThemeLab.Win98Showcase/AvaloniaThemeLab.Win98Showcase.csproj, AvaloniaThemeLab/Examples/AvaloniaThemeLab.CleanJuiceShowcase/AvaloniaThemeLab.CleanJuiceShowcase.csproj, AvaloniaThemeLab/Examples/AvaloniaThemeLab.System7Showcase/AvaloniaThemeLab.System7Showcase.csproj), all built cleanly on AngelSix.Themes.Default and Compact XAML.

## Alternatives considered

Fold all three visual languages into the single Showcase app, losing standalone theme isolation and authentic OS/brand chrome.

## Consequences

Each theme ships as an independent packable library with its own showcase app, Unit-tier tests, and verified headless proof screenshots.
