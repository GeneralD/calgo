# cAlgo — Indicators & Robots for cTrader

![language](https://img.shields.io/badge/language-C%23-178600) ![platform](https://img.shields.io/badge/platform-cTrader-1f6feb) ![domain](https://img.shields.io/badge/domain-forex%20trading-blue) ![framework](https://img.shields.io/badge/.NET-Framework%204.x-512bd4) ![indicators](https://img.shields.io/badge/indicators-200%2B-green) ![robots](https://img.shields.io/badge/robots-75%2B-green) ![status](https://img.shields.io/badge/status-archived-lightgrey)

![A trading-desk workshop where custom forex indicators and automated trading robots are crafted for the cTrader platform](assets/hero.png)

> A large personal collection of custom indicators and automated trading robots (cBots) for the cTrader / cAlgo forex platform.

## Overview

`calgo` is a working library of [cTrader](https://ctrader.com/) extensions written in C# against the **cAlgo API**. It bundles two kinds of artifacts:

- **Indicators** — chart studies that draw values, bands, and signals (moving averages, oscillators, pivots, DeMark / Tom DeMark studies, Ichimoku, ZigZag, Fibonacci tools, and many more).
- **Robots (cBots)** — fully automated trading strategies that open, manage, and close positions based on indicator signals and risk rules.

The repository mixes **original work** (notably the `iCombi` robot series, `Cross Trend`, the `ForexFactory This Week News` indicator, and a shared `cAlgoLib` helper library) with **community studies** collected, ported, or adapted from cTDN, MQL4, and other sources for use and reference.

Each item ships in two forms: the human-readable C# **source project** (`.sln` + `.csproj` + `.cs`) and the compiled cTrader **package** (`.algo`).

## Highlights

- **200+ indicators** and **75+ robots**, each as an isolated Visual Studio solution.
- The **`iCombi`** robot family — a long, iteratively developed original strategy lineage (`iCombi` through `iCombi 8th Infinite Possibility`, with named sub-variants such as `5th 526 -Tsubame Gaeshi-` and `7th Blue Ocean`).
- **`Cross Trend`** — an original cross-pair strategy that splits a cross currency (e.g. `EURJPY`) into its two USD legs, then trades on Bollinger Band width, a Perfect Order trend filter, and a MACD crossover signal.
- **`ForexFactory This Week News`** — an indicator that downloads and overlays the week's economic-calendar events on the chart.
- **`cAlgoLib`** and **`MQ4Lib`** — shared helper libraries (extension methods, an MQL4 compatibility shim) reused across the original projects.

## Usage

These are cTrader desktop platform extensions for **Windows**. The cAlgo API is Windows-only.

### Run the prebuilt packages

Clone the repository into your Windows `Documents` directory so cTrader discovers the `.algo` packages:

```text
%USERPROFILE%\Documents\calgo\
```

cTrader scans its configured sources folder for `.algo` files and lists each indicator / robot in the platform UI.

### Rebuild from source

Open an item's solution in Visual Studio and build it:

```text
Sources/Indicators/<Name>/<Name>.sln
Sources/Robots/<Name>/<Name>.sln
```

Each project references the cAlgo API assembly shipped at `API/cAlgo.API.dll`. Some projects pull additional NuGet packages (for example `ForexFactory This Week News` uses `CsvHelper` and `Newtonsoft.Json`); restore them before building:

```text
nuget restore "Sources/Indicators/<Name>/<Name>.sln"
```

> Note: projects target **.NET Framework 4.x** and depend on the Windows-only cAlgo API. They do not build on macOS or Linux.

## Project layout

```text
calgo/
├── API/                         # cAlgo API assembly + XML docs (build reference)
│   ├── cAlgo.API.dll
│   └── cAlgo.API.xml
├── Sources/
│   ├── Indicators/              # 200+ indicator projects + compiled .algo files
│   │   └── <Name>/
│   │       ├── <Name>.sln
│   │       └── <Name>/
│   │           ├── <Name>.csproj
│   │           └── <Name>.cs
│   ├── Robots/                  # 75+ robot (cBot) projects + compiled .algo files
│   │   └── <Name>/ ...
│   └── Library/                 # shared helper libraries
│       ├── cAlgoLib/            # extension methods, Strategy base, order helpers
│       └── MQ4Lib/              # MQL4 compatibility shim
└── README.md
```

Each indicator / robot lives in its own folder as a self-contained solution; the matching `.algo` package sits alongside the source folder under `Sources/Indicators/` or `Sources/Robots/`.

## Tech stack

- **Language:** C#
- **Platform:** cTrader / cAlgo (Spotware) trading terminal
- **Framework:** .NET Framework 4.x (Client Profile on older projects)
- **Build:** Visual Studio solutions (`.sln` / `.csproj`), NuGet for third-party packages
- **Notable libraries:** `CsvHelper`, `Newtonsoft.Json`, `JsonFx`, `EasyHttp` (news / data projects); custom `cAlgoLib` and `MQ4Lib`
- **Domain:** forex technical analysis and automated trading

---

<sub>Migrated from Bitbucket. Commit history preserved as-is.</sub>
