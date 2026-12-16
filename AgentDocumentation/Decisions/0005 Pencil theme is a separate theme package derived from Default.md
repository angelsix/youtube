# 0005 Pencil theme is a separate theme package derived from Default

Status: Accepted
Date: 2026-12-16

## Context

The Widget Library example showcases the same widgets under two looks: the Default theme and a hand-drawn paper-and-pencil theme with custom typefaces and icons.

## Decision

Add AngelSix.Themes.Pencil as its own theme package under AvaloniaThemeLab/Themes/, derived from AngelSix.Themes.Default, bundling DM Sans and Fraunces fonts (with their license files) and hand-drawn icons. The new manifest is AvaloniaThemeLab/Themes/AngelSix.Themes.Pencil/AngelSix.Themes.Pencil.csproj.

## Alternatives considered

Extending the Default theme with a second style set; a theme variant selected at runtime inside Default.

## Consequences

AvaloniaThemeLab gains a second theme package and two font families; the Widget Library and tests reference both themes.
