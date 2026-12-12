<!-- portfolio-toc:start -->

## Table of Contents

- [Features ✨](#features-)
- [The problem it solves](#the-problem-it-solves)
- [Quick start](#quick-start)
- [Usage](#usage)
- [Packages](#packages)
- [Screenshots](#screenshots)
- [Repo layout](#repo-layout)
- [Documentation](#documentation)
- [Tech Stack](#tech-stack)
- [Roadmap 🗺️](#roadmap-)
- [Contributing & releasing](#contributing--releasing)
- [License](#license)

<!-- portfolio-toc:end -->

![daisyblazor banner](.github/banner.png)

<h1 align="center">🌼 DaisyBlazor</h1>

<p align="center">
  <strong>A Tailwind CSS v4 + daisyUI v5 component library for Blazor.</strong><br/>
  60+ daisyUI-native components, a MudBlazor-compatible API, theming, dialogs, snackbars,
  54 theme-aware chart types, a shippable CSS preset, and a <code>dotnet new</code> template.
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/DaisyBlazor.Components"><img alt="NuGet" src="https://img.shields.io/nuget/v/DaisyBlazor.Components?logo=nuget&label=DaisyBlazor.Components"></a>
  <a href="https://www.nuget.org/packages/DaisyBlazor.Components"><img alt="Downloads" src="https://img.shields.io/nuget/dt/DaisyBlazor.Components?logo=nuget&label=downloads"></a>
  <a href="https://github.com/phmatray/daisyblazor/actions/workflows/ci.yml"><img alt="CI" src="https://github.com/phmatray/daisyblazor/actions/workflows/ci.yml/badge.svg"></a>
  <a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-blue.svg"></a>
  <img alt=".NET 10 | 11" src="https://img.shields.io/badge/.NET-10%20%7C%2011-512BD4?logo=dotnet">
</p>

<p align="center">
  <a href="https://phmatray.github.io/daisyblazor/"><strong>📖 Documentation</strong></a> ·
  <a href="https://phmatray.github.io/daisyblazor/getting-started/">Getting started</a> ·
  <a href="https://www.nuget.org/profiles/phmatray">NuGet</a>
</p>

<p align="center">
  <img src="assets/screenshots/home.png" alt="DaisyBlazor documentation site" width="900">
</p>

---

## Features ✨

- **60+ daisyUI-native components** — organized under daisyUI's own taxonomy: Actions, Data display, Navigation, Feedback, Data input, Layout, and Mockup.
- **MudBlazor-compatible API** — `Button`, `Card`, `Table`, `IDialogService`, `ISnackbar`, `Icons.Material.*` let existing MudBlazor apps migrate incrementally, one `MudX` → `X` rename at a time.
- **`ThemeProvider` theming** — a cascading, MudThemeProvider-style component with 35 built-in daisyUI themes, dark-mode resolution via `prefers-color-scheme`, and SSR-safe persistence to localStorage/cookies.
- **54 SVG chart types** — line, area, bar, pie and donut through Sankey, treemap, sunburst, chord, network, scatter, box plot, violin, heatmaps, calendar, candlestick with technical indicators, Gantt, radar, gauges, waterfall, funnel, Pareto, combo bar-and-line, Smith, polar, shape (floor plans), 3D columns, choropleth maps and more, with stacked, 100%, step and drill-down variants and a range selector. D3 computes the layout (bundled in the package, no npm), Blazor draws the SVG in the active daisyUI theme's colours, and `DaisyBlazor.Charts.Server` renders them on the server for prerendering and static pages.
- **Shippable CSS preset** — one `@import` wires up daisyUI, the theme set, and the class safelist for Tailwind v4 — shipped in the NuGet package, which also runs the Tailwind standalone CLI for you: no Node or npm needed.
- **`dotnet new daisyblazor` template** — scaffolds a fully wired app (Tailwind, daisyUI, DI) in seconds.
- **Live documentation** — [the docs site](https://phmatray.github.io/daisyblazor/) is a Blazor WebAssembly app built with DaisyBlazor: every component live, with its source, a parameter playground, API tables and all 37 themes.

## The problem it solves

Blazor has no first-class Tailwind/daisyUI component story. Today you usually pick one of two paths,
and both have real costs:

- **Adopt a heavyweight component framework** (MudBlazor, Radzen, …) — you inherit its design language,
  its CSS runtime, and its lock-in. Restyling to match a Tailwind/daisyUI design system fights the framework.
- **Hand-roll daisyUI markup** — you write `<button class="btn btn-primary">` everywhere, then re-implement
  theming, dialogs, toasts, form binding, and a Tailwind build by hand in every project.

**DaisyBlazor closes that gap:**

| Pain | DaisyBlazor |
|------|-------------|
| No native daisyUI components for Blazor | **60+ components** mapped to daisyUI's own taxonomy (Actions, Data display, Navigation, Feedback, Data input, Layout, Mockup). |
| Migrating off MudBlazor is all-or-nothing | A **MudBlazor-compatible API** (`Button`, `Card`, `Table`, `IDialogService`, `ISnackbar`, `Icons.Material.*`) — migrate incrementally by renaming `MudX` → `X`. |
| Wiring Tailwind + daisyUI + a class safelist is fiddly | A **shippable CSS preset** — one `@import` enables daisyUI, the themes, and the dynamic-class safelist. |
| Theming/dark-mode is manual | A parameter-driven **`ThemeProvider`** with **35 built-in themes** + your own, dark mode, and SSR-safe persistence. |
| Charts mean a heavy JS dependency or a short list | **54 chart types** drawn as SVG in the active daisyUI theme, with D3 layouts bundled in the package (no npm) and optional server rendering. |
| Starting a new app is boilerplate | `dotnet new daisyblazor` scaffolds a wired app in seconds. |

## Quick start

Scaffold a new app:

```bash
dotnet new install DaisyBlazor.Templates
dotnet new daisyblazor -o MyApp
cd MyApp && dotnet run
```

…or add it to an existing Blazor app:

```bash
dotnet add package DaisyBlazor.Components
```

```xml
<!-- MyApp.csproj: compile Styles/main.css with the Tailwind standalone CLI on every build (no Node/npm) -->
<PropertyGroup>
  <DaisyBlazorBuildCss>true</DaisyBlazorBuildCss>
</PropertyGroup>
```

```csharp
// Program.cs
builder.Services.AddDaisyBlazor();
```

```css
/* Styles/main.css — the package copies the preset to obj/daisyblazor/ on every build. */
@import "tailwindcss";
@import "../obj/daisyblazor/preset.css";
@source "./Components/**/*.{razor,cs}";
```

```razor
<Card>
    <CardContent>
        <h2 class="card-title">Hello DaisyBlazor</h2>
        <Tabs>
            <Tab Title="One">First panel</Tab>
            <Tab Title="Two">Second panel</Tab>
        </Tabs>
        <Button Color="Color.Primary" StartIcon="@Icons.Material.Filled.Check">OK</Button>
    </CardContent>
</Card>
```

Full setup (CSS pipeline, fonts, DI, theming) is in **[Getting started](https://phmatray.github.io/daisyblazor/getting-started/)**.

## Usage

Drop a themed chart straight into a page; there is nothing to install from npm:

```razor
<LineChart Series="_lineSeries"
           Labels="_monthLabels"
           Smooth="true"
           ShowGrid="true"
           ShowPoints="true"
           ShowLegend="true"
           Title="Monthly signups vs. cancellations" />
```

Wrap your app in `ThemeProvider` once to get 35 daisyUI themes, dark-mode detection, and persisted preferences for free:

```razor
@* MainLayout.razor *@
<ThemeProvider>
    <Router AppAssembly="typeof(Program).Assembly">
        ...
    </Router>
</ThemeProvider>
```

Add the pre-paint script to `<head>` in `App.razor` so the saved theme is applied before first paint (no flash, works on static SSR pages, CSP-friendly):

```html
<script src="_content/DaisyBlazor.Components/theme-init.js"></script>
```

Explore every component live on the [documentation site](https://phmatray.github.io/daisyblazor/components), or run it locally:

```bash
dotnet run --project website
```

## Packages

| Package | Version | Description |
|---|---|---|
| **DaisyBlazor.Components** | [![nuget](https://img.shields.io/nuget/v/DaisyBlazor.Components?label=)](https://www.nuget.org/packages/DaisyBlazor.Components) | The component kit: daisyUI-native components + MudBlazor-compatible surface, `ThemeProvider`, dialog/snackbar services, and the CSS preset. |
| **DaisyBlazor.Charts** | [![nuget](https://img.shields.io/nuget/v/DaisyBlazor.Charts?label=)](https://www.nuget.org/packages/DaisyBlazor.Charts) | 54 SVG chart types (line, bar, pie through Sankey, treemap, heatmaps, gauges…) themed by daisyUI. |
| **DaisyBlazor.Charts.Server** | [![nuget](https://img.shields.io/nuget/v/DaisyBlazor.Charts.Server?label=)](https://www.nuget.org/packages/DaisyBlazor.Charts.Server) | Optional: renders the charts on the server (prerendering, static SSR) with Jint, no Node. |
| **DaisyBlazor.Templates** | [![nuget](https://img.shields.io/nuget/v/DaisyBlazor.Templates?label=)](https://www.nuget.org/packages/DaisyBlazor.Templates) | `dotnet new daisyblazor` starter template. |

## Screenshots

<table>
  <tr>
    <td width="50%"><img src="assets/screenshots/data-display.png" alt="Data display components"><br/><sub><b>Data display</b> — cards, table, stats, timeline, chat, carousel…</sub></td>
    <td width="50%"><img src="assets/screenshots/charts.png" alt="Charts"><br/><sub><b>Charts</b> — 54 SVG chart types, theme-aware</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="assets/screenshots/data-input.png" alt="Data input components"><br/><sub><b>Data input</b> — inputs, select, range, rating, validation…</sub></td>
    <td width="50%"><img src="assets/screenshots/home.png" alt="Home"><br/><sub><b>Theming</b> — 35 daisyUI themes, light & dark</sub></td>
  </tr>
</table>

Run the docs site yourself: `dotnet run --project website`.

## Repo layout

```
src/        DaisyBlazor.Components, DaisyBlazor.Charts
templates/  DaisyBlazor.Templates — dotnet new template
website/    documentation site — Blazor WebAssembly, built with DaisyBlazor (GitHub Pages)
tests/      bUnit component tests
docs/       markdown guides, readable on GitHub (the site carries the live versions)
scripts/    update-deps, gen-styles, pack, test-template
```

## Documentation

📖 **<https://phmatray.github.io/daisyblazor/>**

- [Getting started](https://phmatray.github.io/daisyblazor/getting-started/) — install, CSS wiring, DI, fonts.
- [Theming](https://phmatray.github.io/daisyblazor/theming/) — `ThemeProvider`, built-in & custom themes.
- [CSS preset](https://phmatray.github.io/daisyblazor/css-preset/) — what `preset.css` ships and how to install it.
- [Component reference](https://phmatray.github.io/daisyblazor/components/) — every component by daisyUI category.
- [Charts](https://phmatray.github.io/daisyblazor/charts/) — the 54 SVG chart types and server rendering.
- [Migrating from MudBlazor](https://phmatray.github.io/daisyblazor/migration/) — the `MudX` → `X` map.

<!-- portfolio-techstack:start -->

## Tech Stack

- **.NET 10 / .NET 11**
- DaisyBlazor.Components
- DaisyBlazor.Charts
- bunit
- Shouldly
- xunit.v3
- xunit.runner.visualstudio

<!-- portfolio-techstack:end -->

## Roadmap 🗺️

- [ ] Grow chart coverage beyond line/area/bar/pie/donut/sparkline (e.g. radar, scatter)
- [ ] Add more MudBlazor-compatible surfaces to ease larger migrations
- [ ] Expand the `dotnet new daisyblazor` template with more starter layouts
- [ ] Broaden bUnit test coverage across the component set

Track progress and proposals in the [open issues](https://github.com/phmatray/daisyblazor/issues).

## Contributing & releasing

See [CONTRIBUTING.md](CONTRIBUTING.md) for the branch strategy (`main` / `release` / feature branches)
and the automated release pipeline.

## License

[MIT](LICENSE)
