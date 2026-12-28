# 0021 Clean up public theme and showcase APIs after peer review

Status: Accepted
Date: 2026-12-28

## Context

Peer review flagged preview fixtures living on LineGraph public API (Rule 20), an unused LevelTube.FooterText property and BenchDemoDataSource.IsRunning property (Rule 9), and an internal rendering layer exposed publicly as SurfaceEffect.GlassSurfaceLayer.

## Decision

Move LineGraph.PreviewPositive, LineGraph.PreviewNegative, and LineGraph.PreviewDetailed into Design/LineGraphDesignData; remove unused LevelTube.FooterText and BenchDemoDataSource.IsRunning; narrow SurfaceEffect.GlassSurfaceLayer (including SurfaceEffect.GlassSurfaceLayer.GlassSurfaceLayer(), SurfaceEffect.GlassSurfaceLayer.CornerRadius, SurfaceEffect.GlassSurfaceLayer.Finish, SurfaceEffect.GlassSurfaceLayer.SetGlassTarget, and SurfaceEffect.GlassSurfaceLayer.Render) to internal.

## Alternatives considered

Keep unused and internal types public on the theme library surface, violating ThemeRules Rules 9 and 20.

## Consequences

Theme library public API stays minimal and clean; design previews and Showcase bind to LineGraphDesignData.
