# 0011 CompactXamlPage highlights blocks on hover instead of click

Status: Accepted
Date: 2026-12-21

## Context

The Documentation app's Compact XAML page used a click-to-select command (CompactXamlViewModel.SelectChunkCommand) wired through code-behind event handlers, which violated the MVVM conventions the page was being migrated to.

## Decision

Remove CompactXamlViewModel.SelectChunkCommand and drive highlighting from the new HoverAction attached command in AngelSix.Themes.Default, with SyntaxReference re-modelled as SyntaxReferenceItem rows.

## Alternatives considered

Keep SelectChunkCommand and the code-behind event handlers, or move the click handling into a different attached behaviour.

## Consequences

CompactXamlViewModel no longer exposes SelectChunkCommand; the page highlights blocks on hover via HoverAction and SyntaxReferenceItem replaces KeyValueRow for the syntax reference list.
