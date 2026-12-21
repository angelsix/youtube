# 0016 Compile legacy Samples with portable reference packs

Status: Accepted
Date: 2026-12-21

## Context

The published Samples target historical versions of .NET Framework and Xamarin. A current SDK host lacks their targeting packs and cannot run the original full-framework weavers.

## Decision

AgentDocumentation/LegacySamples.csproj restores pinned references for the original desktop projects. It compiles the Android project sources against modern Android reference assemblies and the original support library and validates declared resource files. The published Sample projects stay unchanged.

## Alternatives considered

Retargeting the Samples would break the Videos. Omitting legacy projects from the build would leave their source unchecked.

## Consequences

Portable builds check individual projects rather than solution configurations. BinaryViewer and the third WPF Sample compile into separate intermediate directories on SDK hosts. Validating their post-processing requires full-framework MSBuild. Building an APK still requires the Xamarin toolchain. The portable Android check cannot establish compatibility with the original device API level.
