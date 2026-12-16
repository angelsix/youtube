# 0006 Widget Library example app showcases the Default and Pencil themes

Status: Accepted
Date: 2026-12-16

## Context

The theme Lab needs a runnable example that composes the new Default theme widgets into full pages under both the Default and Pencil themes, with a live page-scale control, covered by headless tests.

## Decision

Add AvaloniaThemeLab.WidgetLibrary as a new example app under AvaloniaThemeLab/Examples/, referenced by the solution, the test project and the ThemeEngine guide. The new manifest is AvaloniaThemeLab/Examples/AvaloniaThemeLab.WidgetLibrary/AvaloniaThemeLab.WidgetLibrary.csproj.

## Alternatives considered

Extending ThemePlayground with more sections; a separate documentation-only gallery.

## Consequences

AvaloniaThemeLab gains a sixth example app; the test project references it and its window tests run headless.
