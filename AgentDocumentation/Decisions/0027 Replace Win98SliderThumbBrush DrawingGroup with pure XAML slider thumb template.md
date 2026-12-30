# 0027 Replace Win98SliderThumbBrush DrawingGroup with pure XAML slider thumb template

Status: Accepted
Date: 2026-12-30

## Context

Win98Theme previously built `Win98Theme.Win98SliderThumbBrush` and `Win98Theme.Win98SliderVerticalThumbBrush` in C# using DrawingGroup and GeometryDrawing.

## Decision

Remove both code-behind brushes and render the Win98 slider thumb with pure XAML Path templates in Slider.axaml, backed by shared GradientBrushes in AngelSix.ThemeEngine.

## Alternatives considered

Keep DrawingGroup brushes in C# code-behind.

## Consequences

Zero visual DrawingGroup construction in C#; slider thumb re-themes reactively via @Color tokens.
