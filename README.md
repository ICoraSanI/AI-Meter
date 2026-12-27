# AI Meter 1.0.2 · Windows x64

Exit older copies from the notification area. Extract the entire ZIP into a permanent folder and open AI-Meter.exe. Keep Bridge.exe and the extension folder alongside it. The standalone HTML preview does not connect to accounts.

## Manage accounts

Use Manage accounts on the dashboard or App setting → Provider accounts → Manage. The dashboard, provider choices and mini panel show connected providers only. A provider waiting for its first usage report stays in Manage accounts. Disconnect stops local updates and hides the provider. It does not revoke the provider's own login. No pasted summaries are required.

- **GPT / Codex** — Choose Connect. Complete browser authorization and return to the app. The official Codex app-server reads Codex limits every minute after success and slows down after errors. These may differ from normal ChatGPT chat limits. Requires the OpenAI Codex desktop package or codex.exe on PATH.
- **Claude** — Choose Start Claude. Sign in if prompted and use the Claude Code window it opens. The session-only status line reports five-hour and weekly usage after the first response when supported by your plan. Only this launched session supplies updates. A new session replaces the old link. It does not change global Claude settings or monitor logs. No prompts are sent by AI Meter. See https://code.claude.com/docs/en/statusline.
- **Gemini** — Choose Enable sync and confirm local registration. In chrome://extensions or edge://extensions enable Developer mode, select Load unpacked and choose this release's extension folder. If upgrading, disconnect the old integration first and reload the extension from the new folder. Choose Open Gemini, sign in, reload the tab and open Settings → Usage Limits. Leave the English usage panel visible. The extension forwards changed, explicitly labeled percentages locally. It cannot retrieve usage from a closed page or detect logout. Use one Gemini profile at a time. If the site layout changes, readings may be unavailable.

The app checks local Claude and Gemini updates at the chosen interval. A dash means unavailable. Zero is shown as 0%. Readings older than ten minutes or past a reported reset are suppressed. Reopen Gemini's usage panel or use the linked Claude session for a new observation. Five-hour usage is labeled separately from daily usage.

## Mini panel placement

Go to Taskbar → Panel placement → Monitor. Select a Windows display or follow the primary display. Choose left, center or right, then select Mini panel. The strip sits above the taskbar on that screen. Click the strip to return to the main dashboard on the primary display. Windows display changes refresh the list. If the selected display is removed, AI Meter uses the primary screen until the saved display ID returns.

## Privacy and build

Settings, snapshots, connection markers and the dedicated Codex home are under %LOCALAPPDATA%\AI Meter\1.1 for compatibility. Codex manages its credentials. Keep this folder private. The Claude status helper only writes usage and timestamps. Gemini registers a current-user native messaging host named local.aimeter.gemini. Disconnect before removing the extension or moving the app. Disable Start with Windows before moving the executable.

This unsigned build uses WebView2 Runtime and the x64 WebView2 SDK libraries available with Office Power Query on the development PC or alongside the executable. Run icons.ps1 to package artwork.png, python compose.py to regenerate index.html, and test.ps1 to compile and run checks. The simulated feeds do not verify live account permissions. AI Meter is independent and provider information may be delayed or unavailable.
