# AI Meter - AI handoff prompt

Copy this prompt into the AI coding tool you use, and attach the files listed in the reference plan.

---

You are helping build **AI Meter**, a compact Windows desktop app that shows AI provider usage limits. Read the attached `AI-Meter-page-template.md` and `AI-Meter-Reference-Plan.md` first. Treat them as the agreed product direction. The HTML files are visual mockups; inspect them before changing the interface.

## Product requirements

- Target Windows desktop, with a compact indicator integrated into or closely associated with the Windows taskbar. Investigate what native Windows supports before promising a true taskbar extension. Explain constraints and propose the closest supported implementation if Windows does not allow the exact design.
- Providers: GPT/OpenAI, Claude/Anthropic, and Gemini/Google.
- On first launch, let the user choose providers and sign in to the ones they use. Usage retrieval must be automatic after sign-in; do not add manual usage-entry fields.
- Show daily usage-limit percentage. Show weekly percentage underneath when available. Clearly identify unavailable data and never fabricate a percentage or limit.
- Prefer official provider APIs where they expose the needed account usage and limit data. Consider reading signed-in provider account pages only as a fallback after checking feasibility, provider terms, security, and fragility.
- The desired refresh target is every 10 seconds, but respect provider quotas, back off on rate limits, and show last successful update. Do not promise this interval until validated per provider.
- Taskbar appearance: provider logo mark without a surrounding circle, then a thin daily meter; a thinner weekly meter directly below. Each provider's meter color matches that provider. A connection problem turns the provider logo and percentage red.
- Taskbar settings: choose Bar, Percentage, or Both; choose whether to show the weekly limit (off means keep its percentage and meter visible but dimmed); choose whether “Day” and “Week” words prefix percentages; choose provider label Beside or On top (On top places the provider name above the meters); choose which connected providers appear.
- App setting: Start with Windows, minimize to taskbar, close-button behavior, Dark/Light/Follow Windows, refresh interval, connection alerts, provider account management.
- At the bottom of settings, include the app version and a disclaimer that data depends on providers and may be delayed/unavailable, and that AI Meter is independent.
- Use official provider-supplied logo assets in a shipped app, subject to brand rules. The mockup SVG marks are approximations, not production logos.
- Keep the interface modern, compact, readable, keyboard accessible, and honest about connection/data states.

## Implementation approach

1. Inspect the existing repository and follow its current framework if source code exists. Do not replace or migrate an existing project without a concrete reason.
2. If starting fresh, try Rust first. Evaluate a suitable Rust Windows UI approach and verify native taskbar integration, provider sign-in, credential storage, accessibility, and packaging before committing.
3. If Rust cannot meet a required UI or Windows integration need, explain the specific blocker and compare practical alternatives before changing languages. The owner prefers Rust if feasible.
4. Optimize for low idle CPU and memory use: avoid busy polling, unnecessary background threads, excessive dependencies, and needless UI redraws. Use event-driven updates where possible, respect provider rate limits, and back off appropriately.
5. Design a provider adapter boundary so each provider can have its own supported sign-in, usage fields, reset windows, errors, and refresh limits.
6. Store authorization secrets using an appropriate Windows credential store. Never store raw passwords.
7. Keep unavailable, disconnected, loading, stale, and error states distinct from a true zero.
8. Before implementing website scraping, verify provider terms and security implications, and explain maintenance risks.
9. Deliver an implementation plan first if provider data access, Rust UI support, or taskbar integration is uncertain. Clearly separate confirmed features from assumptions.
Do not invent provider API capabilities, provider usage limits, reset times, or access permissions. Ask the project owner when a product decision cannot be inferred from the reference files.

---


