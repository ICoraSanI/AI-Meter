# AI Meter: future update prompt

Read README.md, existing code and tests, then inspect the requested change. The files in docs/ are historical product design references, not proof of implemented features.

Current implementation: v1.0.2, Windows x64 WinForms/C# .NET Framework host and WebView2 HTML/CSS/JavaScript UI. Host.cs owns window lifecycle and messaging, Displays.cs handles monitors, Gpt.cs implements Codex app-server, Claude.cs launches and reads a linked Claude Code session, ClaudeInput.cs receives usage-only status payloads, Sync.cs configures and consumes local Gemini data, Bridge.cs validates native messages, and extension/ contains the browser integration. compose.py combines references/ with style.css and app.js into index.html. Preserve this framework unless the owner explicitly approves a justified migration; Rust was the earlier preference, not the current implementation.

Preserve automatic account connection and usage retrieval, connected-provider-only display, distinction between unavailable/zero/stale data, provider-specific limit window labels and reset handling, mini panel monitor placement, themes, bar/percentage/both modes, optional daily/weekly labels and dimmed weekly display. Avoid fabricating percentages; Codex limits are not general ChatGPT limits. Gemini requires the visible supported usage panel. Claude requires the linked session and supported status fields.

Protect account data; no passwords, tokens, cookies, browser profiles or usage snapshots in source control. Use documented/provider-permitted interfaces only. Keep the app lightweight and respect rate limits. Build and test using test.ps1; use compose.py when UI sources change, icons.ps1 when artwork changes. Test any actual provider changes with authorized accounts, explicitly report limitations. Keep release version and docs consistent. Separate source code from downloadable installer/portable release assets.

Requested change:
[Describe the new update here.]
