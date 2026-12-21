# 0009 Add multi-targeted AvaloniaThemeLab.Documentation example app

Status: Accepted
Date: 2026-12-21

## Context

The ThemeEngine guide lived in a single HTML file; we needed a runnable Avalonia 12 documentation website demonstrating Pencil and Default theme switching across Desktop and WebAssembly.

## Decision

Add AvaloniaThemeLab/Examples/AvaloniaThemeLab.Documentation/AvaloniaThemeLab.Documentation.csproj multi-targeted to net10.0 and net10.0-browser with its own AvaloniaThemeLab.Documentation.sln, split page views, and reusable AngelSix.Themes.Default widgets (NavigationShell, AccentCard, GuideCard, AccentSwatchGrid, Callout, KeyValueTable).

## Alternatives considered

Keep separate Documentation, Desktop, and Browser sibling folders under Examples/, or leave documentation only in ThemeEngine.html.

## Consequences

Single folder under Examples/ matches the other example apps while still producing both a Desktop executable and a browser-wasm AppBundle from one project.
