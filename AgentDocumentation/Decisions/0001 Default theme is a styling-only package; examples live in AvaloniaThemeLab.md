# 0001 Default theme is a styling-only package; examples live in AvaloniaThemeLab

Status: Accepted
Date: 2026-12-07

## Context

AngelSix.Themes.Default ships as a NuGet theme package while AvaloniaThemeLab provides runnable showcase apps, icon galleries, and tests.

## Decision

Ship AngelSix.Themes.Default under AvaloniaThemeLab/Themes/AngelSix.Themes.Default/ with ControlThemes, tokens, and icons only. Keep example apps under AvaloniaThemeLab/Examples/ and keep generic reusable controls and converters in AngelSix.ThemeEngine.Controls.

## Alternatives considered

Bundle preview views and showcase apps inside the theme package, or publish under the Avalonia.* prefix.

## Consequences

Consumers get a lean theme package under the AngelSix.* package namespace, while the Lab maintains a direct ProjectReference for fast iteration and separate getting-started examples.
