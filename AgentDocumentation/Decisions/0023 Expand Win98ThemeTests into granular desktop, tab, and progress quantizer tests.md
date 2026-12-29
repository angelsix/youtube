# 0023 Expand Win98ThemeTests into granular desktop, tab, and progress quantizer tests

Status: Accepted
Date: 2026-12-29

## Context

Upgrading Win98Showcase to a full interactive desktop and whole-chunk progress bar required targeted assertions for Start Menu, Taskbar, Notepad, Explorer, tab merge, and chunk quantization.

## Decision

Replace the single combined Win98ThemeTests.Win98Showcase_renders_distinct_light_and_dark_frames_and_supports_live_interaction test method with 12 granular AvaloniaFact and AvaloniaTheory tests covering every Win98 pixel-perfection and desktop interaction rule.

## Alternatives considered

Keep one monolithic test method that obscures which Win98 feature regressed.

## Consequences

All 12 Win98 tests pass independently in 1s with clear failure isolation.
