# 0010. Destructive actions confirm by a second click on the same button

- Status: Accepted
- Date: 2026-12-03
- Issue: #29

## Context

#29 adds the first destructive action: deleting a service. A slip of the mouse must not delete anything, so the action needs a confirmation. The options were a separate confirmation page, a MudDialog on the list, and a button that has to be clicked twice.

## Decision

- A destructive action's button arms on the first click: it reads "Confirm <action>" in the filled error colour. A second click on it acts.
- The second click counts only between 500 ms and 5 s after the first. Earlier (a double-click, key repeat), the armed button is `aria-disabled` (not `disabled`, which would drop keyboard focus) and the server ignores the click. After 5 s the button disarms; a confirm that arrives later arms again instead of acting.
- Times come from the injected `TimeProvider`. `Components/Confirmation/` holds it, shaped like `EditForm`/`EditContext`: `ConfirmationContext` is the rule, `ConfirmButton` the button, and `ConfirmScope` owns one context and cascades it to the buttons inside it.
- One armed button per scope (normally one scope per page): arming another disarms the first, and a stale timer never disarms a button armed after it.

## Rejected alternatives

- **Confirmation page**: an extra page and round trip for a small yes/no.
- **MudDialog on the page**: needs a dialog provider in the page and is heavier for one yes/no.

## Consequences

A page with a destructive button takes input in the sense of [ADR 0009](0009-static-ssr-by-default.md), so it is `InteractiveServer`, prerendered, with the button locked until interactive. There is no explicit Cancel: waiting is the cancel.

## Enforced by

`ConfirmationContextTests` (timing, one armed key, stale timers, with `FakeTimeProvider`); `DeleteService.feature` ("Delete a service after confirming", "An unconfirmed delete expires and keeps the service", "Double-clicking Delete does not delete the service", "Arming another service disarms the first"); `review` for other destructive actions.
