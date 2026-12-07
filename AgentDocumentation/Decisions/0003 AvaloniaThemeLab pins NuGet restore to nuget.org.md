# 0003 AvaloniaThemeLab pins NuGet restore to nuget.org

Status: Accepted
Date: 2026-12-07

## Context

Developer machines may carry global NuGet folder feeds for local pre-release package testing, which can hide missing or outdated published packages.

## Decision

AvaloniaThemeLab/NuGet.config clears inherited feeds and pins package sources to nuget.org.

## Alternatives considered

Inherit machine-wide NuGet feeds directly in AvaloniaThemeLab.

## Consequences

AvaloniaThemeLab always builds and restores cleanly against published NuGet packages on any machine; local package iteration requires temporarily adding a local feed or publishing a package version.
