# 0019 Default theme uses Avalonia.Skia for liquid glass surface rendering

Status: Accepted
Date: 2026-12-28

## Context

SurfaceEffect renders GPU-blurred liquid glass with a normal-map refraction rim and the PrismBackdrop renders a rotating 3D crystal scene. Both need direct Skia access on the render path rather than the platform-neutral Avalonia drawing surface.

## Decision

Add a direct Avalonia.Skia package reference (version 12.1.6) to AngelSix.Themes.Default so SurfaceEffect and PrismBackdrop can draw through ISkiaSharpApiLeaseFeature and SkiaSharp.

## Alternatives considered

Drawing the glass effect purely with Avalonia brushes and effects; using ExperimentalAcrylicBorder; keeping the Skia dependency in each example app.

## Consequences

AngelSix.Themes.Default now depends on Avalonia.Skia, which also brings SkiaSharp into the theme package; glass rendering is Skia-specific.,
