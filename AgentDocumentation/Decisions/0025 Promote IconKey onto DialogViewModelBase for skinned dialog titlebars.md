# 0025 Promote IconKey onto DialogViewModelBase for skinned dialog titlebars

Status: Accepted
Date: 2026-12-29

## Context

DialogSurface skins such as Win98 need access to the dialog's icon key directly from DialogViewModelBase without casting to showcase-specific subclasses.

## Decision

Promote IconKey onto DialogViewModelBase and remove the duplicate hiding properties Win98AppDialogViewModel.IconKey and AlertDialogViewModel.IconKey (initializing IconKey in their constructors instead).

## Alternatives considered

Hide the base property with the new keyword on each Win98 subclass.

## Consequences

Eliminates CS0108 warnings and lets any DialogSurface skin read IconKey uniformly.
