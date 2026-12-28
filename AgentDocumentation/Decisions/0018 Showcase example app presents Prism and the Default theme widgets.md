# 0018 Showcase example app presents Prism and the Default theme widgets

Status: Accepted
Date: 2026-12-28

## Context

The visual-style gallery needed a cohesive home separate from the ThemePlayground control harness, which must stay untouched for its LightDarkPreview tests.

## Decision

Add AvaloniaThemeLab.Showcase as a desktop example project under AvaloniaThemeLab/Examples/ that boots PrismTheme with live skin, accent, mode and glass switching. The new manifest is AvaloniaThemeLab/Examples/AvaloniaThemeLab.Showcase/AvaloniaThemeLab.Showcase.csproj, added to AvaloniaThemeLab.sln and referenced by AvaloniaThemeLab.Tests.

## Alternatives considered

Extending AvaloniaThemeLab.ThemePlayground; adding a mode inside AvaloniaThemeLab.Documentation.

## Consequences

AvaloniaThemeLab gains an extra example project and the test project builds it; the Prism theme and its widgets are exercised through PrismThemeAndShowcaseTests.
