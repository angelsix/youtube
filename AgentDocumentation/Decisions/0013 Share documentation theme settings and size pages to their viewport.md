# 0013 Share documentation theme settings and size pages to their viewport

Status: Accepted
Date: 2026-12-21

## Context

The Documentation header and interactive samples need the same palette, theme and scale. Looking up the window from the sample left the standalone page with disconnected controls. The code comparison lost its heading at phone width and switching routes moved the incoming page.

## Decision

Inject one ThemeSettingsViewModel into the shell and samples. Move MainViewModel.ActiveThemeName, MainViewModel.GrowScaleCommand, MainViewModel.ResetScaleCommand, MainViewModel.Scale, MainViewModel.ScaleLabel, MainViewModel.ShowingDefault, MainViewModel.ShrinkScaleCommand, MainViewModel.ThemeToggleLabel, MainViewModel.TogglePaletteCommand and MainViewModel.ToggleThemeCommand to the shared Settings property. Remove CompactXamlViewModel.PaneColumns because AdaptiveGrid measures the available width. Remove PageTransitionHost.Duration and PageTransitionHost.SlideOffset so the cached page appears at its final position.

## Alternatives considered

Duplicating commands would let settings diverge. Binding through a view ancestor prevents standalone hosting. A fixed column count forces narrow text on small screens.

## Consequences

Documentation bindings use Settings for shared commands and state. The shell retains one page model per route on the UI thread. The underline animates independently of page layout. Callers outside this sample that used the removed members need to update their bindings.
