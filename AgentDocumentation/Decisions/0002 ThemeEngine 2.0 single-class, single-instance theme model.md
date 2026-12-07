# 0002 ThemeEngine 2.0 single-class, single-instance theme model

Status: Accepted
Date: 2026-12-07

## Context

Earlier theme iterations split tokens, ThemeStyles<T>, and hand-built ThemeContext instances across separate types, allowing theme copies to drift.

## Decision

Each theme is one ThemeBase subclass (e.g. DefaultTheme : ThemeBase) that carries both tokens and auto-loaded ControlThemes/Styles, included directly as <DefaultTheme />. An app creates one theme instance and ThemeRegion.IsDark resolves light and dark variants from it.

## Alternatives considered

Keep separate ThemeStyles<T> and ThemeContext classes, or name the base class Theme (which collides with Theme namespaces and Avalonia properties).

## Consequences

Eliminates duplicate theme instances across windows and tests (tests share the single instance serially), removes boilerplate style registration, and avoids namespace collisions.
