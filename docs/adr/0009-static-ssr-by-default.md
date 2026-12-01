# 0009. Static SSR by default; interactive server per page, prerendered, inputs locked until interactive

- Status: Accepted
- Date: 2026-12-01
- Issue: #15

## Context

MudBlazor ([ADR 0008](0008-use-mudblazor-for-ui-components.md)) works best interactive, which invites making the whole app interactive. But an interactive page needs a live server connection: after every deploy or restart open tabs show the reconnect dialog, each tab holds server memory, and several replicas need sticky sessions.

#23 showed that a prerendered form can be submitted before its connection is up, and fixed it by turning prerender off. That had a cost: with `HeadOutlet` static, a page rendered only after connecting never gets its `<PageTitle>` into the browser tab.

## Decision

- Pages render as static SSR by default. `App.razor` and `Routes.razor` set no render mode.
- A page that takes input opts in with `@rendermode InteractiveServer` (prerendered), and no other render mode or `[RenderMode…]` attribute.
- Such a page disables every input and submit button until `RendererInfo.IsInteractive` is true, so the prerendered markup can't be used before the connection is live. Disable each MudBlazor control through its `Disabled` parameter; a `<fieldset disabled>` doesn't reach their own state.
- MudBlazor components that need interactivity (popovers, dialogs, snackbars) appear only on interactive pages, and their provider sits inside that interactive part, not in the static layout.

## Rejected alternatives

- **Interactive app-wide, prerender off**: the simplest fit for MudBlazor, and what its maintainers assume. But every page needs the connection, and read-only pages show a loading state until it is up.
- **Interactive app-wide, prerender on**: the same connection costs.
- **Prerender off on input pages** (#23's fix): the page's title never reaches the browser tab.

## Consequences

Read-only pages stay plain HTTP: fast and unaffected by reconnects. An input page arrives rendered with its title, inputs locked for the moment it takes to connect. Its `OnInitialized` runs twice (prerender, then interactive), so it must stay side-effect free. A title computed after load, in the interactive render, does not reach the static `HeadOutlet`. A page that needs a popover-based component must host its provider itself.

## Enforced by

`ArchitectureTests.RenderModes_AreStaticByDefaultOrInteractiveServer`; `Navigation.feature` "The browser tab names the page"; `review` for the input lock and for which pages take input.
