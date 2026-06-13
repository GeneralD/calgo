# calgo — Project Context

> Migrated from Bitbucket to GitHub. Full commit history is preserved as-is
> (no history rewrite). Some commits predate the migration; messages and
> structure reflect the original Bitbucket repo.

## What this is

A large personal collection of **cTrader / cAlgo** trading extensions written
in C#:

- **Indicators** (`Sources/Indicators/`, 200+) — chart studies derived from
  the cAlgo API `Indicator` base class.
- **Robots / cBots** (`Sources/Robots/`, 75+) — automated trading strategies
  derived from the cAlgo API `Robot` base class.
- **Shared libraries** (`Sources/Library/`) — `cAlgoLib` (extension methods,
  a `Strategy` base, order helpers) and `MQ4Lib` (an MQL4 compatibility shim
  used by ported MetaTrader studies).

The repo mixes **original work** with **community studies** collected/ported
from cTDN, MQL4, and other sources. Treat third-party studies as reference
material; the clearly original lineage is the `iCombi` robot family,
`Cross Trend`, the `ForexFactory This Week News` indicator, and `cAlgoLib`.

## Stack

- **Language:** C# (mostly `// ReSharper`-annotated, tab-indented in the
  original code; ported MQL4 code is space-indented and machine-generated).
- **Platform:** cTrader / cAlgo (Spotware). The `cAlgo.API` assembly is
  **Windows-only** — none of this builds or runs on macOS/Linux.
- **Framework:** .NET Framework 4.x (some `.csproj` use `Client` profile).
- **Build:** one Visual Studio `.sln` per indicator/robot. NuGet for
  third-party deps. API reference assembly committed at `API/cAlgo.API.dll`
  (projects reference it via a relative `HintPath`).

## Layout & conventions

- Every item is a **self-contained solution folder**:
  `Sources/<kind>/<Name>/<Name>.sln` + `Sources/<kind>/<Name>/<Name>/<Name>.cs`.
- The **compiled `.algo` package** sits next to the source folder
  (e.g. `Sources/Robots/Cross Trend.algo`). `.algo` files are **binary**
  cTrader packages (magic bytes `algo`), not text — do not try to read/diff
  them as source. The source of truth is the `.cs`/`.csproj`.
- Folder and file names contain **spaces** and occasional special characters
  (`Cyf_ADX+.algo`, `iCombi 5th 526 -Tsubame Gaeshi-`). Always quote paths.
- Original cAlgo classes follow the cAlgo attribute pattern:
  `[Indicator(...)]` / `[Robot(...)]`, `[Parameter(...)]` for tunables,
  `[Output(...)]` for plotted series, with `Calculate(int index)` (indicators)
  or `OnStart`/`OnTick`/`OnStop` (robots).
- `Cross Trend` is a good example of the author's idiomatic style: guard-clause
  early returns, LINQ over loops, small single-purpose private methods, custom
  extension methods (`Symbol.LeftCurrency()`, `bb.LastWidth()`).

## Gotchas

- **Committed build/package artifacts.** A few projects have `bin/`, `obj/`,
  and NuGet `packages/` directories checked into git despite a `.gitignore`
  that lists them — they were committed before the ignore rules applied. Known
  offenders:
  - `Sources/Indicators/ForexFactory This Week News/packages/` (bundled
    `CsvHelper`, `Newtonsoft.Json` (~2.6 MB nupkg), `JsonFx`, `EasyHttp` DLLs)
  - `Sources/Indicators/ForexFactory This Week News/.../obj/`
  - `Sources/Indicators/Perfect Order/.../obj/`
  - `Sources/Indicators/USD Crossed/.../obj/`
  - `Sources/Robots/Manual Trading Helper v2/.../obj/`

  **Do not rewrite history to purge these** — history is intentionally
  preserved post-migration. If they need to go, remove them in a normal commit
  (`git rm -r --cached`) rather than a filter/rebase.
- **Large binaries in history.** `.git` is ~74 MB. The biggest tracked blobs
  are several ~2.4 MB `.algo` packages (`Sample Machine Learning`,
  `iCombi 5th 526 3rd/4th`), the `Newtonsoft.Json` nupkg, and
  `API/cAlgo.API.xml` (~1.1 MB). Expected for a compiled-package repo.
- **`.DS_Store` files** are tracked in a few directories (`./`, `Sources/`,
  `Sources/Indicators/`, `Sources/Robots/`) — macOS cruft, harmless.
- **No secrets.** Scanned: no hardcoded API keys/tokens/passwords. The Prowl /
  Notify-My-Android push bots take the API key as a user-supplied
  `[Parameter("Prowl API Key")]` at runtime, not baked into source.
- **External endpoints.** News/data projects fetch from third-party URLs
  (`dailyfx.com`, `forexfactory`, `api.prowlapp.com`, etc.). Several are old
  and may be dead links; some attribution comments point at `ctdn.com`,
  `mql5.com`, `2calgo.com` source pages.
- **MQL4-ported files are huge and generated.** Studies like
  `Pattern Recognition Master v3`, `Mijo ZigZag Auto Trend Line`, `TD Sequential`
  are 1000+ line auto-translations (via the `MQ4Lib` shim). They are not
  hand-written; avoid "cleaning them up" — they mirror the MetaTrader original.

## Working in this repo

- This is an **archived/reference** collection, not an actively iterated app.
  There is no test suite, CI, or runtime entry point — verification means
  opening a solution in Visual Studio on Windows and loading the `.algo` into
  cTrader.
- When editing an original project, mirror the existing style of that file
  (the author's own code uses tabs + guard clauses + LINQ; ported code does
  not — match whatever you're editing).
- Quote every path (spaces everywhere).
