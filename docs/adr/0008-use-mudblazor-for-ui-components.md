# 0008. Use MudBlazor as the UI component library

- Status: Accepted
- Date: 2026-12-01
- Issue: #15

## Context

The pages were unstyled HTML with no shared layout, and more pages are coming (#7 Create service). Each page styling its own controls would drift. MudBlazor, Microsoft Fluent UI Blazor and Radzen Blazor were compared; all three are MIT-licensed and target .NET 11.

## Decision

- Pages are built from MudBlazor components on its default theme, inside the shared `MainLayout` (app bar with the app name and the main navigation).
- No other UI component library or CSS framework.
- No externally hosted fonts or assets: MudBlazor's CSS and JS come from the package (`_content/MudBlazor/...`), and text uses MudBlazor's system font fallback.
- Custom CSS only in `wwwroot/app.css` or a scoped `.razor.css`.

## Rejected alternatives

- **Fluent UI Blazor 5**: Microsoft-maintained and works more under static SSR, but v5 is young and its API changed a lot from v4, so examples and agent knowledge lag.
- **Radzen Blazor**: strong data grids we don't need yet, heavier, and a vendor with paid upsells (premium themes, Studio).
- **Plain CSS**: no dependency, but every page hand-styles its own controls.

## Consequences

New pages get a consistent look with little markup. The app depends on MudBlazor's release cadence for new .NET versions (9.14.0 was the first to target .NET 11). Interactive MudBlazor features (popovers, dialogs, snackbars) work only on interactive pages ([ADR 0009](0009-static-ssr-by-default.md)).

## Enforced by

`ArchitectureTests.RazorFiles_HaveNoInlineStylesOrExternalAssets` (no inline styles or `<style>` blocks, no externally hosted assets in `.razor` or `.css` files); `review` for which components a page uses.
