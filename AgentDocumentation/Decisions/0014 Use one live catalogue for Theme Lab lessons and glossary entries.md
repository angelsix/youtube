# 0014 Use one live catalogue for Theme Lab lessons and glossary entries

Status: Accepted
Date: 2026-12-21

## Context

The static samples and separate glossary drifted from the theme. Searching could not show a control in use. The accent table rendered identifiers as ordinary prose.

## Decision

Use the compiled control previews and their embedded Compact XAML source, plus dedicated widget templates shared by the tour and the glossary. Replace ExamplesViewModel.VisualLayersCode and ExamplesViewModel.WidgetCardCode with the selected lesson source. Replace GlossaryViewModel.SelectKindCommand with direct binding to SelectedKind. Theme controls now render inline code, colour tooltips and animated accent surfaces.

## Alternatives considered

A second collection of copied control templates would diverge from the shipped skins. Executing editable markup would add an unnecessary runtime dependency and would differ across browser and desktop.

## Consequences

The documentation bundle includes the control sources. Preview changes are compiled into the next build. Native popup, window and decoration parts are explained through their host because an embedded specimen cannot own a native top level.
