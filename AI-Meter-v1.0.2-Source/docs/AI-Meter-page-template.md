# AI Meter - page planning template

## Page 1: Overview (draft)

**Purpose:** Show how much of each connected AI provider's daily and weekly usage limits have been consumed, plus connection health, in a compact modern taskbar panel. No manual usage entry.

**First-run flow:** Show GPT, Claude, and Gemini as provider choices in the first window. The user chooses which providers to sign in to. Once connected, their cards appear in the overview.

**Each provider card:**
- Provider name and recognizable colored logo mark.
- Connection state: provider color when connected, gray when disconnected, red when there is a problem.
- Daily limit used as a percentage with a progress bar.
- Weekly limit used directly underneath the daily limit, also as a percentage with a progress bar, when supported.
- Show a precise amount only if the provider exposes a reliable limit and current usage value.

**Display settings:** Daily, weekly, or both. Provider logo/name above or beside usage. Usage-limit indicators can use provider color; connection problems remain red and disconnected providers remain gray.

**Important data state:** If a provider does not expose a trustworthy limit, show "Limit unavailable" rather than inventing a percentage or treating missing data as zero. Each provider may have different limit definitions.

**Mockups:** `ai-meter-dashboard-mockup.html` previews the panel/settings pages. `ai-meter-taskbar-concepts.html` previews the built-in taskbar indicator and has clickable Bar/Percentage/Both and Beside/On top choices. All values are illustrative.

## Page 2: Settings (draft)

### App setting
- Start with Windows.
- Minimize to taskbar, and choose whether closing the window minimizes or exits the app.
- Theme: dark mode, light mode, or follow Windows.
- Automatic refresh interval and background refresh behavior.
- Connection alerts for expired sign-ins or provider errors.
- Privacy and sign-in information; manage, reconnect, or disconnect provider accounts.

### Taskbar
- Built-in taskbar indicator: provider logo circle followed by usage indicator. Exact Windows integration method needs implementation research.
- Switch the usage indicator between a bar, a percentage, or both.
- Label placement: beside uses the provider logo; On top replaces the logo with the provider name.
- Choose which connected providers appear; allow one, several, or all.
- Choose daily, weekly, or both usage views.
- Put provider logo/name above or beside the usage.
- Show provider-color usage limit progress when reliable limit data is available. For a connection problem, color the provider mark and percentage red.
- Optional compactness controls: compact or comfortable panel size.
- At the bottom of settings, show app name, version, and a short disclaimer about provider data availability and independent-app status.

## Page 3: App behavior and data retrieval (draft)

**Provider selection and sign-in:** The first window presents GPT, Claude, and Gemini. User selects a provider and signs in; the app retrieves data automatically after authorization. No manual usage entry.

**Preferred data-source order:** Use an official provider API when it exposes the needed account usage and limit data. If it does not, investigate a signed-in provider website/account page as a fallback only where technically feasible and consistent with provider terms and security requirements. Website layouts can change and may require renewed sign-in, so this fallback needs clear failure handling.

**Refresh target:** Check usage limits every 10 seconds, subject to provider API quotas, permitted access methods, and app reliability. Back off when rate-limited or when data has not changed; display the last successful check. Do not promise a 10-second interval until each provider's access method is confirmed.

**Automatic behavior:** Refresh connected providers in the background, update the panel, and surface disconnected/expired-login/error states with a reconnect action. Protect sign-in tokens using Windows credential storage where supported; never store raw passwords.

**Open design/technical decisions:** What counts as a daily/weekly limit for each provider, reset timezone, provider data availability, and whether weekly limits exist. A percent needs both a trustworthy current-usage value and a defined limit.

## Taskbar appearance direction

Compact native taskbar indicator based on the user drawing: a provider mark followed by a thin yellow daily usage bar, with a thinner weekly usage bar directly beneath it. Taskbar settings can switch between bar, percentage, or both. Beside mode uses the provider logo; On top mode puts the provider name above the meters. Preview supports dark and light themes; the OpenAI mark adapts from light to dark for contrast, while Claude and Gemini use their recognizable marks/colors. On a connection problem, turn the provider mark and numeric percentage red. Current preview vector marks are approximate; use official provider-supplied assets in the shipped app, subject to their brand rules.

## Language/framework choice

No project source files were present in the workspace when this draft was made, so the existing app framework could not be confirmed. The owner prefers **Rust if feasible** and wants low CPU and memory use. For a fresh Windows app, evaluate Rust UI options and confirm taskbar integration, provider authentication, secure storage, and packaging. Avoid busy polling and unnecessary background work. If Rust cannot support a required feature, explain the specific blocker and alternatives before switching languages. If project source files exist, prefer the existing framework unless there is a concrete reason to migrate.




