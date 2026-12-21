# 0015 Use Compact XAML page roots and typed collections in Theme Lab

Status: Accepted
Date: 2026-12-21

## Context

Each documentation page repeated its model, heading bindings, collection presenters and panel templates. Nested templates needed explicit page ancestors to reach commands.

## Decision

Use ThemeEngine 3.2.0 with Default 2.2.0 and Pencil 1.1.0. DocPage replaces DocPageShell as the root for six pages. Repeat infers collection items, Root resolves the owning view model and Same replaces TourPreview.IsCurrent with a reference identity test. Shared tour templates live in TourTemplates.axaml.

## Alternatives considered

Keeping the separate page shell preserves the old bindings but duplicates the frame. A separate runtime interpreter would bypass the normal Avalonia compiler.

## Consequences

The application keeps its ViewLocator and service registrations. The compiler supplies inferred design context and generates standard Avalonia templates. Use DataType for unknown collection element types and an explicit prefix when local root names collide.
