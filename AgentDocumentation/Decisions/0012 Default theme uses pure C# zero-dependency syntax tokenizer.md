# 0012 Default theme uses pure C# zero-dependency syntax tokenizer

Status: Accepted
Date: 2026-12-21

## Context

`AngelSix.Themes.Default` previously referenced `TextMateSharp.Grammars` (ADR 0004), which pulled in `TextMateSharp` and the native C library `Onigwrap` (`libonigwrap.dylib` / `onigwrap.dll` / `libonigwrap.a` for WebAssembly). When `TextMateSharp 2.0.5` made `TextMateSharp.Internal.Grammars.TokenizeLineResult` internal, downstream consumers failed to build with `CS0122`, and `CodePalette` only ever mapped five semantic roles (`Keyword`, `Identifier`, `Literal`, `Comment`, `Number`).

## Decision

Remove `TextMateSharp.Grammars` from `AngelSix.Themes.Default` and replace it with a pure C#, zero-dependency, linear-time `SyntaxTokenizer` supporting XAML/XML/HTML, C#, C++/C, Java, JSON/JSONC, JS/TS, CSS/SCSS, Shell/Bash/PowerShell, Python, and SQL.

## Alternatives considered

Keeping `TextMateSharp.Grammars` pinned on `2.0.2` or switching to `ITokenizeLineResult` only (retains native `Onigwrap` binaries, WASM bundle bloat, and third-party dependency surface).

## Consequences

`AngelSix.Themes.Default` has zero syntax-highlighting NuGet dependencies and zero native binaries, compiles cleanly for Desktop, Headless, AOT, and WebAssembly, and tokenizes code snippets in linear time with cached per-role `TextRunProperties`. As an intentional trade-off, highlighting covers the built-in language set above rather than all 50+ TextMate grammars; unknown languages render cleanly as plain text.
