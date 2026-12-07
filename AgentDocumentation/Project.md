# youtube

Project instructions for agents working in this repo (`github.com/angelsix/youtube`).

## Overview

This repository is a public collection of self-contained code **Samples** accompanying AngelSix YouTube **Videos** and **Series** (`angelsix.com/youtube`). It is not a single product: there is no shared build, no shared domain, and no single entry point. Each top-level folder is an independent Sample or **Lab** that stands on its own.

### Active / substantial .NET Samples and Labs

- **`AvaloniaThemeLab/`** — `AvaloniaThemeLab.sln` (`net10.0`). Active **Lab** and theming playground containing the `AngelSix.Themes.Default` theme package (`AvaloniaThemeLab/Themes/AngelSix.Themes.Default/`), five example apps under `AvaloniaThemeLab/Examples/` (`AvaloniaThemeLab.ThemePlayground`, `AvaloniaThemeLab.GettingStarted`, `AvaloniaThemeLab.Minimal`, `AvaloniaThemeLab.Icons`, `AvaloniaThemeLab.BuildingWidgets`), and headless tests under `AvaloniaThemeLab/Tests/AvaloniaThemeLab.Tests/`. Consumes `AngelSix.ThemeEngine` via NuGet (whose source lives in a separate private repo); `AvaloniaThemeLab/NuGet.config` pins package restore to `nuget.org`. Theme documentation lives in `AvaloniaThemeLab/ThemeEngine.html`, `AvaloniaThemeLab/ThemeRules.html`, and `AvaloniaThemeLab/ThemePhilosophy.html`.
- **`Avalonia BatchProcess/Source/`** — `BatchProcess3.sln` (`net10.0`). Multi-project Avalonia desktop Sample (`BatchProcess3`, `BatchProcess3.Core`, `BatchProcess3.Desktop`, `BatchProcess3Host`) using central package management (`Directory.Packages.props`).
- **`AvaloniaLoudnessMeter/`** — `AvaloniaLoudnessMeter.sln` (`net7.0`). Avalonia desktop audio loudness meter Sample with its own `Directory.Build.props`.
- **`StreamElectronics/Software/`** — `StreamElectronics.csproj` (`net10.0`, standalone project with no `.sln`). Avalonia multimeter Sample with simulated gauges.

### Legacy teaching Samples

Each is pinned to the framework and structure shown in its published Video — do not upgrade TFMs or refactor across Sample boundaries:

- **`WPF/`** — `01-WpfBasics`, `02-TreeViewsAndValueConverters`, `03-TreeViewsSimpleViewModel`.
- **`C# Beginners/`** — `BasicCalculator`, `BitwiseOperators`, `ConsoleApplication1`, `TicTacToe`.
- **`C# General/`** — `DelegatesMethodsLambdas`, `Windows Installer Wix DotNet Core`.
- **`ASP.Net Core/`** — `EntityFrameworkBasics`, `MVCBasics` (`test.sln`), `SqlConnector`.
- **`DependencyInjectionExample/`** and **`DotNetCoreDependencyInjection/`**.
- **`Tasks/`** — `TasksInConsole`, `TasksInWPF`.
- **`FileFormats/BinaryViewer/`**, **`Email HTML Template/EmailSendTester/`**, **`Xamarin Android/Android Lifecycle/`**.

### Non-.NET and asset folders

- **`WebDevelopment/`** (HTML/CSS/Sass lessons), **`Github Pages Jekyll Guide/`**, **`Windows 10 Dark Theme/`**, **`Visual Studio Shortcuts/`**, **`AngelSix/`** (wallpapers), **`StreamElectronics/Resources/`**.

## Agent files

- `AgentDocumentation/Project.md` (this file): project overview, layout, and project-specific rules.
- `AgentDocumentation/Glossary.md`: agreed vocabulary (`Channel`, `Sample`, `Video`, `Series`, `Lab`).
- `AgentDocumentation/Decisions/`: recorded architectural decisions for active Labs.
- `AgentDocumentation/DemoRun.md`: how to start, capture, and tear down the repo's runnable UI Sample.
- `AgentDocumentation/Memory.md`: project long-term memory, kept on the local machine only (gitignored).
- `AgentDocumentation/Sessions/`: per-session `SessionMemory-*.md` reflection files (gitignored).

## Rules

Inherits all global rules from `AgentDocumentationGlobal/Global.md` (safety, no-secrets, naming, push-back, no workarounds). Project-specific rules:

- **Stay inside one Sample.** Never refactor across top-level Sample folders or unify build props across Samples. Changes in one Sample have zero blast radius into any other.
- **Do not upgrade legacy Samples.** Keep historical Video Samples pinned to their original TFM, folder names, and asset names so published video links and walkthroughs remain valid.
- **Match the Sample's own setup.** Respect per-Sample `Directory.Packages.props`, `Directory.Build.props`, and `NuGet.config` files. Never commit `*.g.cs` generated files (ignored in `.gitignore`).
- **Use the Glossary's terms.** Refer to top-level projects as **Samples** (or **Labs** for ongoing playgrounds), accompanying **Videos** or **Series** on the **Channel**.
- **Minimal, public-safe comments.** Keep code comments in active Labs brief and public-safe (no plan/task numbers, no internal history, no personal notes).
- **Icon SVG filenames in `AvaloniaThemeLab`.** Keep SVGs under `AvaloniaThemeLab/Themes/AngelSix.Themes.Default/Icons/Svg/` and `AvaloniaThemeLab/Examples/AvaloniaThemeLab.Icons/Icons/Svg/` in PascalCase — `[IconGallery(SvgFolder = "Icons/Svg")]` generates C# icon properties and XAML markup tokens directly from those filenames.

## Public repository — confidentiality rules

Never commit to or push this repository without Luke's explicit approval for that specific change, even when a task says "commit and push". It is public: every commit is seen. A push also waits for Luke to approve it in a local prompt, and refuses without that.

This is a PUBLIC GitHub repository. Its audience includes people who have no relationship to AngelSix. Therefore:

- **Never record information about other repositories** in any file here — not their names, locations, folder structures, or contents. Refer to them only as "a separate private repo".
- **Never record absolute local filesystem paths** (e.g. `/Users/<name>/...`). Paths relative to this repo are fine.
- **Never disclose business details of AngelSix's other ventures** (company sites, products, customers, incidents) beyond what is already public on angelsix.com.
- **Never name internal infrastructure or agent-toolchain specifics** — server/hostnames, model identities, private tool names, workflow internals — even in code comments, MSBuild props, or doc prose. Build files ship to every fork; a comment explaining *why* a target exists must describe the engineering reason generically, never the measurement environment it came from. Proprietary tools referenced by build steps must degrade silently when absent (detect natively, skip), because a public clone will never have them.
- Session notes (`AgentDocumentation/Sessions/`, gitignored) are exempt from shipping but NOT from these rules — assume anything written there could be recovered from history.
- When unsure whether a fact is public, treat it as non-public and leave it out.
