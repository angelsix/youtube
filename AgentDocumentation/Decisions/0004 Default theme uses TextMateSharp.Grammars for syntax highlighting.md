# 0004 Default theme uses TextMateSharp.Grammars for syntax highlighting

Status: Superseded by 0012
Date: 2026-12-16

## Context

The Default theme's CodePreview widget highlights code snippets via SyntaxHighlighter.cs, which needs a TextMate grammar loader.

## Decision

AngelSix.Themes.Default references the TextMateSharp.Grammars NuGet package (2.0.2) to load TextMate grammars for the CodePreview widget's syntax highlighting.

## Alternatives considered

Hand-rolled tokenizer per language; a third-party Avalonia syntax-highlighting control.

## Consequences

The theme package gains one NuGet dependency; grammar resources ship with the package and code samples in widgets are highlighted without extra setup.
