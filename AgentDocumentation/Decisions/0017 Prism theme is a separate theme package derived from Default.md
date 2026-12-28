# 0017 Prism theme is a separate theme package derived from Default

Status: Accepted
Date: 2026-12-28

## Context

AvaloniaThemeLab needs an original obsidian-slate, indigo and cyan look built strictly on the Default theme's tokens, without adding new tokens or breaking stage overrides.

## Decision

Add AngelSix.Themes.Prism as its own theme package under AvaloniaThemeLab/Themes/, derived from AngelSix.Themes.Default and overriding only colour seeds, surface fills, concentric radius and auto-hiding scrollbars. The new manifest is AvaloniaThemeLab/Themes/AngelSix.Themes.Prism/AngelSix.Themes.Prism.csproj.

## Alternatives considered

Adding another accent or mode to DefaultTheme; a runtime variant inside Default; hand-written style overrides on top of Default.

## Consequences

AvaloniaThemeLab gains a third theme package and the Showcase example and tests reference it.
