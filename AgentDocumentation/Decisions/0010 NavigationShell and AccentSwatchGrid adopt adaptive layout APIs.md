# 0010 NavigationShell and AccentSwatchGrid adopt adaptive layout APIs

Status: Accepted
Date: 2026-12-21

## Context

The Documentation app needs a responsive navigation shell and an accent swatch grid that reflow at breakpoints; the fixed ShowDrawerToggle flag and fixed Columns count cannot adapt to window width.

## Decision

Replace NavigationShell.ShowDrawerToggle with computed IsCompact/IsWide/ShowWordmark driven by CompactBreakpoint and WordmarkBreakpoint in ArrangeOverride, and rename AccentSwatchGrid.Columns to MaxColumns so the grid reflows up to that column count.

## Alternatives considered

Keep ShowDrawerToggle and Columns as-is and add separate adaptive widgets alongside them.

## Consequences

The Default theme widget API changes: ShowDrawerToggle and Columns are removed; NavigationShell gains CompactBreakpoint, WordmarkBreakpoint, IsCompact, IsWide and ShowWordmark; AccentSwatchGrid gains MaxColumns.
