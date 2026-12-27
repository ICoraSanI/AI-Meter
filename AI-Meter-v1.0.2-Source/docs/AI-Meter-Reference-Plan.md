# AI Meter - reference plan

## Purpose

This file explains how to use the project handoff files and captures the design references so another AI or developer can continue the work consistently.

## Files in this handoff

- `AI-Meter-page-template.md` - agreed requirements for overview, settings, app behavior, and recommended framework direction.
- `AI-Meter-AI-Prompt.md` - ready-to-copy implementation prompt.
- `ai-meter-dashboard-mockup.html` - first-window and settings concepts, including daily/weekly limit cards and App setting/Taskbar sections.
- `ai-meter-taskbar-concepts.html` - focused built-in taskbar concept with interactive display controls.
- `AI-Meter-Reference-Plan.md` - this guide.

## Visual reference: taskbar mockup

Open `ai-meter-taskbar-concepts.html` in a browser. Controls are interactive:

- **Bar / Percentage / Both** changes how the daily and weekly usage is represented.
- **Show weekly limit: On / Off** dims the weekly percentage and weekly meter when Off; it leaves them present as a subtle reference.
- **Words before percentages: On / Off** adds/removes the “Day” and “Week” words.
- **Provider label: Beside / On top** uses the provider mark beside the meter or puts the provider name above it.
- **Preview theme: Dark / Light** previews contrast changes.

The sample percentages are invented solely to explain layout. They are not real account values. The Claude red state is an example of a connection problem.

### Desired taskbar shape

Each provider should read as a horizontal unit: provider logo mark, daily limit meter, and weekly limit meter directly below. Use the provider's color for its mark and both meters. Do not draw a circular border around the logo. If there is a provider connection problem, make the logo and numeric percentage red. For On top label placement, put the provider name above its meters.

### Logo accuracy

Current inline vectors in the taskbar concept are visual approximations and should not be mistaken for official logos. Replace with official/provider-supplied assets in production, follow provider brand rules, and do not recolor official marks contrary to those rules. Error indication may need an adjacent red status marker if recoloring a logo is not permitted.

## Product flow

1. First run presents GPT, Claude, Gemini as provider options.
2. User chooses a provider and completes its supported sign-in/authorization flow.
3. AI Meter automatically retrieves account usage and any supported daily/weekly limits.
4. The compact taskbar display shows connected providers selected by the user.
5. On stale data, expired login, missing limits, or provider error, clearly show the right state and offer reconnect/help as appropriate.
6. Settings are divided into **App setting** (application behavior) and **Taskbar** (what the small taskbar indicator displays).

## Questions to resolve before coding provider integrations

- What official account usage API or supported account page exists for each provider, and what exact plan/usage fields can it return?
- Does each service offer daily limits, weekly limits, or both? How does it define usage and resets?
- Is a 10-second polling interval allowed and practical? What are each provider's rate limits and backoff requirements?
- Can the exact taskbar indicator be built into the Windows taskbar, or must it be a tray icon, taskbar-pinned app, or anchored flyout?
- Which official logo assets are permitted for the intended product use?

## Suggested technical direction

No source project was available when these mockups were made. The owner prefers **Rust if feasible** and wants the app optimized for low CPU and memory use. For a fresh project, investigate Rust Windows UI choices and verify native taskbar integration, sign-in, secure credential storage, accessibility, and packaging first. Avoid busy polling, excess background work, heavy dependencies, and needless redraws. If Rust cannot support a required feature, explain the blocker and practical alternatives before changing languages. If source code exists in a later workspace, prefer its existing framework unless there is a concrete reason to migrate.

## Status meanings

- Connected and current: normal provider color.
- Disconnected: muted/gray and clear reconnect action.
- Connection error: red numeric value and error status; don't present stale data as current.
- Loading: explicit loading indicator.
- Limit unavailable: say unavailable; do not infer a 0% or create a synthetic limit.
- Stale: show last successful update and retry/backoff status.

