# 0020 Showcase Build Studio page becomes a batch flash dashboard

Status: Accepted
Date: 2026-12-28

## Context

The Showcase example app's Build Studio page was reworked from a linear firmware build-stage list into a batch gang-flash dashboard: the demo now presents flash slots, target boards, pass rates and a power-profile chart. In AvaloniaThemeLab/Examples/AvaloniaThemeLab.Showcase/ViewModels/MainWindowViewModel.cs this replaced the old public example view-model types BuildStageViewModel and its properties, and the old presentation properties on BuildStudioPageViewModel.

## Decision

Replace BuildStageViewModel with FlashSlotViewModel (SlotCode, TargetName, CheckSummary, StatusBadge, StatusAccent, Completion, IsArmed) and rework BuildStudioPageViewModel around Slots, the power-profile series, diagnostic log and pass/target properties. This removes the old BuildStageViewModel public API (BuildStageViewModel, BuildStageViewModel.BuildStageViewModel(), BuildStageViewModel.Detail, BuildStageViewModel.Duration, BuildStageViewModel.IsEnabled, BuildStageViewModel.Name, BuildStageViewModel.Progress) and the old BuildStudioPageViewModel properties (BuildStudioPageViewModel.BuildDelta, BuildStudioPageViewModel.BuildNumber, BuildStudioPageViewModel.FlashDetail, BuildStudioPageViewModel.FlashUsage, BuildStudioPageViewModel.Stages, BuildStudioPageViewModel.VerificationDetail, BuildStudioPageViewModel.VerificationStatus). The Showcase example app is a demonstration gallery with no external consumers.

## Alternatives considered

Keep the old build-stage view model alongside a new dashboard view model; leave the page showing a build-stage list; move the new dashboard to a separate page.

## Consequences

Only the AvaloniaThemeLab.Showcase example app is affected; PrismThemeAndShowcaseTests is updated to construct MainWindowViewModel with autoStartDemo: false so the demo timer stays idle in the headless test. No theme package or public library API changes.
