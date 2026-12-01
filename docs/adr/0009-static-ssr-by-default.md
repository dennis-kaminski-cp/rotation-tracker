# 0009. Static SSR by default; interactive server per page, prerender off

- Status: Accepted
- Date: 2026-12-01
- Issue: #15

## Context

MudBlazor ([ADR 0008](0008-use-mudblazor-for-ui-components.md)) works best interactive, which invites making the whole app interactive. But an interactive page needs a live server connection: after every deploy or restart open tabs show the reconnect dialog, each tab holds server memory, and several replicas need sticky sessions. #23 also showed that a prerendered form can be submitted before its connection is up.

## Decision

- Pages render as static SSR by default. `App.razor` and `Routes.razor` set no render mode.
- A page that takes input opts in with `@rendermode @(new InteractiveServerRenderMode(prerender: false))`, and no other render mode.
- MudBlazor components that need interactivity (popovers, dialogs, snackbars) appear only on interactive pages; their provider sits inside that interactive part.

## Rejected alternatives

- **Interactive app-wide, prerender off**: every page needs the connection, and read-only pages show a loading state until it is up.
- **Interactive app-wide, prerender on**: the same connection costs, and forms accept input before they are live.

## Consequences

Read-only pages stay plain HTTP: fast, cacheable, and unaffected by reconnects. Interactive pages take a moment to come alive. A page that needs a popover-based component must host its provider itself. Because `HeadOutlet` stays static, an interactive page's `<PageTitle>` does not reach the browser tab, and `FocusOnNavigate` does not move focus to its `<h1>` (true for New project since #23). Fixing that means an interactive `HeadOutlet`, which needs a new ADR.

## Enforced by

`ArchitectureTests.RenderModes_AreStaticByDefaultAndInteractiveWithoutPrerender`; `review` for which pages take input.
