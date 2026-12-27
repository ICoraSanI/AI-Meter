# AI Meter

**Windows x64 | Version 1.0 | Native Rust | Optional WinRust widget**

AI Meter shows how much of your AI usage allowance is left. Check the tray near the Windows clock, open the dashboard for individual windows and reset times, or put a short summary on the WinRust bar. You can also follow the visible activity of a ChatGPT Dot.

| Source | What you see | How it updates |
| --- | --- | --- |
| ChatGPT / Codex | Remaining percentages and available reset times | The installed OpenAI account service refreshes about every 20 seconds. ChatGPT limits match only on plans with shared allowances. |
| Claude Code | Five-hour percentage and weekly percentage when supplied | Optional status line command, triggered by Claude Code |
| Claude or Gemini | Session and available weekly percentages | Select **Sign in** on each card. AI Meter checks the open usage page every 20 seconds. |
| ChatGPT Dot | Activity such as working, waiting or done | Optional Windows accessibility checks while the Dot view is available |

The screenshots use sample readings. The three providers have separate allowances. AI Meter does not combine them into one score or estimate how many prompts you have left.

[Install](#quick-start) | [Upgrade](#upgrade-from-gpt-meter-or-dot-meter) | [Providers](#provider-dashboard-and-tray-menu) | [Settings](#windows-settings) | [WinRust](#winrust-setup) | [Troubleshooting](#troubleshooting) | [Build](#build-from-source) | [Publish](#publish-to-the-winrust-mod-store)

## Quick start

1. Save `AIMeter-1.0.exe` in a permanent folder on a Windows x64 PC. The portable app needs no Rust installation. The distributed EXE is unsigned. Use a copy from a source you trust or build it yourself.
2. Double-click the EXE. The first screen is **Settings**. Leave **Monitor Dot** off for usage tracking alone. The Dot name and email can both stay blank.
3. Choose **Save settings**. To get GPT limits, install the Microsoft Store ChatGPT package and choose **Sign in with ChatGPT**. Finish sign-in through OpenAI within three minutes. The browser and ChatGPT window can close once the account is linked.
4. For Claude or Gemini, choose **Sign in** on the provider card. Each provider uses its own browser login. Follow the [browser setup](#sign-in-to-claude-and-gemini) below. No OpenAI login is required for these two cards.
5. Choose **To tray** to hide the window. Right-click the icon near the clock and choose **Open AI Meter** to return. Check the hidden icons arrow if needed. Choose **Quit** to stop the app completely.

## Upgrade from GPT Meter or Dot Meter

1. In the previous version, turn off **Start with Windows** if enabled, save and choose **Quit** from the tray. This prevents two versions launching together. Keep the existing profile.
2. Run `AIMeter-1.0.exe`. The app looks for `profile.json` under `%LOCALAPPDATA%` starting with `AIMeter`, `GPTMeter`, then `DotMeter`. It uses the first existing profile in place, including its account directory. It does not merge folders. New profiles use `AIMeter`.
3. Verify your monitoring and tray choices. If needed, enable startup in AI Meter and update the executable path in Claude Code. Sign in again if the account service requests it.
4. An existing GPT Meter or Dot Meter widget can continue receiving updates. To use the new widget name, leave **WinRust bar** checked, save and open the WinRust search card once. Once the new line appears, remove the old widget if desired.

## Reading the dashboard

- **5 hours** and **Weekly** are separate windows. With 81% left over five hours and 42% left this week, the tray icon shows **42**. The tray number always uses the lowest current GPT percentage, even if a different provider is lower.
- **A** means setup is open or no fresh GPT reading is available. A missing reading is different from **0%**, which means the displayed allowance is exhausted. GPT readings expire at the reported reset or after 15 minutes without a fresh reading.
- **Resets in** shows the time until a reported reset. A provider can omit a reset time. The age shows when AI Meter last read the value. A web page can display an older value even when AI Meter checked it recently.
- **Refresh usage** requests another GPT check. Use **Disconnect account** to sign out of the app's OpenAI service.
- **Account mismatch** means the optional email differs from the service account. Correct it or clear the field. The email check cannot identify two workspaces with the same address.

## Provider dashboard and tray menu

Left-click the tray icon to open the quick menu. Choose **Settings**, click the button beside **Left-click tray icon** to cycle through Quick menu, Dashboard and Settings, then save. Right-click always opens the menu. This controls the icon near the clock, separate from WinRust text.

### Sign in to Claude and Gemini

1. Save Settings and choose **Sign in** on the Claude card. Complete login on [Claude](https://claude.ai/settings/usage). Open **Settings > Usage** if the sign-in flow takes you elsewhere. Keep the current session percentage visible.
2. Keep the page in the foreground until AI Meter reads it. Allow at least 20 seconds. If the card says **Waiting for usage**, check that the page shows an English session label and an explicit percentage used or remaining.
3. Choose **Sign in** on the Gemini card. Sign in at [Gemini](https://gemini.google.com/app). Choose **Settings > Usage limits** as described in [Google's usage guide](https://support.google.com/gemini/answer/16275805). Leave that view in the foreground until a reading appears.
4. To track both at once, use two separate browser windows. Keep the usage tab selected in each. After the first successful reading, you can work in a different window. **Stop** ends that card's browser checks and clears its web reading. It leaves you signed in to the website. Use **Stop** and then **Sign in** to select a different window.
5. After restarting AI Meter, choose **Sign in** again for the web cards. Your browser may remember your account. AI Meter does not save browser credentials or automatically open those pages at Windows sign-in.

**What the 20-second check does.** GPT checks use the installed account service. They pause while editing settings and may take longer during login or when the service is busy. The two web cards use Windows UI Automation to read English text on supported provider pages. The app checks the foreground browser until it finds a matching usage view. It then checks that window and verifies the page address before and after reading. It does not reload pages, force server updates or access browser cookies. Browser support depends on Chrome, Edge, Brave or Firefox exposing the document URL and readable labels.

**What the cards mean.** Web shows the session percentage left. For example, 21% used becomes 79% left. A weekly value appears when available. The app needs a recognizable session label and a percentage marked used, consumed, left or remaining. A credits balance, a warning alone or an unlabeled progress bar is insufficient. Unsupported layouts, localization, suspended tabs and missing allowances can leave a card waiting. Restore or refresh the usage page if it stops updating. Only the site can confirm the latest allowance.

The account email in Settings applies only to GPT. For Claude and Gemini, confirm the account in the browser. The browser checks are independent of **Monitor Dot**. Percentages cannot be typed into the app. Older typed entries are ignored and are dropped when you save settings.

### Optional Claude Code integration

[Claude Code status line](https://code.claude.com/docs/en/statusline) can pass five-hour and weekly limits to AI Meter on supported accounts. Place the executable in a stable path. For example, with the file in C:/Tools, merge this setting into your Claude Code settings.json. Keep a backup. This replaces any existing status line command.

```json
{
  "statusLine": {
    "type": "command",
    "command": "C:/Tools/AIMeter-1.0.exe --claude-status"
  }
}
```

Restart Claude Code. When its status line runs, AI Meter reads the supplied JSON on standard input and saves only the quota snapshot to claude-limits.json beside profile.json. The card shows **Code** for these readings. Active web monitoring takes priority. Allow about ten seconds after leaving Settings. Five-hour readings expire at the reported reset or after 24 hours. To stop this integration, remove the command and delete the Claude snapshot file with the app closed. This integration is event driven. It cannot force Claude Code to supply fresh values every 20 seconds.

## Windows settings

Quit the previous version before running the new executable. Open **Settings** from the dashboard or tray menu. Choose **Save settings** after making changes. All three Windows options start off.

- **Start with Windows** launches AI Meter when you sign in to this Windows account. Keep the executable in a permanent folder. This adds an AIMeter entry to the current user's Windows Run key. Turn it off before moving, replacing or deleting the executable, then enable it from the new location if desired.
- **Start in tray at sign-in** hides the dashboard on automatic launch when the tray is available. Opening the executable manually still shows the dashboard.
- **Close to tray** keeps usage updates running when you click X. Right-click the tray icon and choose **Quit** to exit.

| Control | Effect |
| --- | --- |
| Monitor Dot | Enables activity detection. Off detaches the page and disables desktop window scanning. |
| Dot name | Matches the sidebar label when monitoring is on. |
| Email | Optional account check for GPT readings only. |
| WinRust bar | Installs the widget if needed and writes display updates. |
| Left-click tray icon | Click the current choice to cycle through the quick menu, dashboard and settings. Right-click always opens the menu. |
| Provider sign-in | The dashboard has separate Sign in and Stop buttons for Claude and Gemini. |

**Save settings** applies changes. **Cancel** returns to the dashboard without saving once a profile exists. The dashboard's Monitor Dot checkbox saves directly when a name is already available. Minimize keeps the window on the taskbar. **To tray** hides it.

## Optional Dot activity

1. Enable **Monitor Dot** on the dashboard or choose **Turn on Dot monitoring** from the tray. If asked, enter your Dot's exact sidebar name in **Settings** and choose **Save settings**.
2. Choose **Open Dot** and select your Dot at [chatgpt.com/dots](https://chatgpt.com/dots). For an existing tab, choose **Attach tab** and switch to it within 30 seconds. Keep the Dot chat or its Activity or Progress view selected. A separate window helps if you use other tabs.
3. If you see **Show Dot tab**, restore the window and select the page again. If you see **Select Dot**, check the name and select your Dot. **Open** means the page is visible but has no clear activity label.

Windows accessibility labels supply the activity status. AI Meter checks ChatGPT and Codex desktop windows and the linked Dot page about every four seconds. During attachment, it looks for the foreground browser's document URL at `https://chatgpt.com/dots` or a subpath. Brave, Edge, Chrome and Firefox can work when they expose that URL. A suspended page, a different language or a layout change may hide or misidentify an activity. The app cannot retrieve Dot activity from account sign-in alone or read private reasoning.

With monitoring enabled, if account limits are unavailable, AI Meter can read clearly labeled percentages from the desktop Settings → Usage page. This snapshot expires after 15 minutes. A configured email must also be visible on that page. Turning monitoring off drops this fallback immediately.

## WinRust setup

The checkbox in **Settings** installs the bundled `ai-meter.rhai` widget if needed and enables updates. If installed from the store, keep the same checkbox on and run the companion app. The widget alone cannot sign in or start the app. If the bar stays blank, verify that WinRust is running, save the checkbox again and open its search card. A conflicting local widget with different code is left untouched.




The widget checks its settings every two seconds. Its display expires after about 18 seconds without an update. Leaving Settings open can temporarily hide the bar. Return to the dashboard to resume updates.

| Example bar text | How to read it |
| --- | --- |
| `GPT 5h 81% Week 42%` | Both GPT windows are available. |
| `GPT 42% Claude 68% Gemini 54%` | The lowest GPT window, a Claude session reading and a Gemini session reading. |
| `Working GPT 42% Claude 68%` | Dot activity appears before the provider values. |

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| No GPT percentage | Confirm the Microsoft Store ChatGPT package is installed and current. Close Settings, sign in and use **Refresh usage** from the tray. |
| Limits differ from ChatGPT | Check the account, workspace and whether the plan shares limits with Codex. The meter shows the windows returned by the account service. |
| Claude or Gemini waits for usage | Bring the selected usage window to the foreground for a full check. Use English labels. If you closed the original window, choose Stop and sign in again. |
| A web reading disappears | The selected window may have changed tabs or stopped exposing the usage page. Restore the selected page. No percentage is shown when the latest check fails. |
| Claude Code shows no reading | Check the command path, restart the CLI and wait for an update containing `rate_limits.five_hour.used_percentage`. Stop Claude web monitoring to display the Code source. |
| Monitor Dot cannot find a page | Check the exact Dot name, restore the browser and select the correct tab. Use **Attach tab** again. |
| WinRust unavailable | Start WinRust to create its mods folder, then reopen AI Meter settings. Check for an existing modified script before installing. |
| Two tray icons after sign-in | Quit the old app and disable its startup entry. Enable **Start with Windows** in the version you want to keep. |
| Closing the window leaves the app running | **Close to tray** is enabled. Right-click the tray icon and choose **Quit**. |

## Privacy and local files

Each Windows user chooses their own account. Sign in only on the provider's own website. Never put passwords, API keys, cookies or access tokens into the settings fields. The browser session, linked GPT account and Claude Code session can belong to different people. Check the source of each reading on shared computers.

The profile folder is `%LOCALAPPDATA%\AIMeter` on a new installation. Upgrades can keep using `%LOCALAPPDATA%\GPTMeter` or `%LOCALAPPDATA%\DotMeter`.

| Location | Contents |
| --- | --- |
| `profile.json` in the profile folder | Plain-text preferences, optional email, Dot name, left-click choice and startup preferences |
| `account` in the profile folder | Separate account-service home. The service is configured to use Windows credential storage. |
| `claude-limits.json` in the profile folder | Optional Claude quota values and timestamps. The raw status line input is discarded. |
| `%APPDATA%\WinRust\mods\ai-meter.rhai` | Optional widget script |
| `%APPDATA%\WinRust\mods\settings\ai-meter.ini` | Display text and expiry time. Older widgets use the corresponding older filename. |
| `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` | Optional `AIMeter` value containing the executable path and `--startup` |

GPT sign-in and limit checks use the installed OpenAI service. Browser checks and Dot monitoring process accessible labels locally. Web readings stay in memory and may appear in the WinRust display file. The WinRust widget reads its settings without network permissions. Keep profile and account directories out of GitHub. Redact email addresses, Dot names and other personal information in screenshots.

## Uninstall

1. Remove the AI Meter command from Claude Code and restore your prior status line if you had one.
2. Stop any web cards. To end browser sessions, sign out on each site. Choose **Disconnect account** from the tray if you linked GPT. Turn off **Start with Windows** and **WinRust bar** in Settings. Save and quit.
3. Delete the executable. If you want to erase local settings, remove only the profile folder in use. Older versions can share that folder.
4. Remove the optional widget and its matching settings file if you no longer use them.

## Source package

| File or directory | Purpose |
| --- | --- |
| `Cargo.toml` and `Cargo.lock` | Rust dependencies, version and release settings |
| `src/main.rs` | Window events, preferences, startup registration, timers and tray actions |
| `src/display.rs` | Native Windows controls, dashboard drawing and icon rendering |
| `src/connect.rs` and `src/limits.rs` | Find the installed account service, handle sign-in and read quota windows |
| `src/providers.rs` | Validate and process Claude Code input |
| `src/read.rs` | Read signed-in usage views, optional Dot status and desktop usage labels |
| `src/bar.rs` and `ai-meter.rhai` | Write the short-lived bar summary and display it in WinRust |
| `src/preview.rs` and `docs/` | UI tests and screenshots made from sample data |
| `.github/workflows/windows.yml` | Windows build and test workflow |
| `winrust-submission/` | Catalog entry, pull request description and optional Git patch |

## Publish to the WinRust Mod Store

### 1. Release the Windows companion

1. Extract `AIMeter-1.0-Source.zip`. [Create a public GitHub repository](https://github.com/new) called `AIMeter` under `ICoraSanI`. If you change the owner or repository name, update the release links, widget author and submission files before building.
2. Upload the **contents** of the extracted folder. Check that `Cargo.toml`, `README.md`, `ai-meter.rhai` and `src` are at the repository root. Include hidden files such as `.github` for the Windows build workflow. Keep profiles and credentials off GitHub.
3. On the repository page, go to **Releases** and create a release. Create tag `v1.6.0`, attach `AIMeter-1.6.exe` as a release asset and publish. Test the [release link](https://github.com/ICoraSanI/AIMeter/releases) while signed out. The supplied Windows executable is unsigned.

### 2. Submit the widget

1. Read the [WinRust publishing guide](https://github.com/HuhDept/WinRust/blob/main/mods/README.md#publishing-a-mod), then [fork WinRust](https://github.com/HuhDept/WinRust/fork). Create a branch called `add-ai-meter` from the latest `main` in your fork.
2. On that branch, open `mods`, choose **Add file → Upload files** and upload just `ai-meter.rhai` from the project root. Commit to `add-ai-meter`.
3. Edit `mods/index.txt` on the same branch. Keep every existing entry and append this single line from `winrust-submission/index-entry.txt`. Save with LF line endings.

```text
ai-meter.rhai | AI Meter | Tracks GPT limits, Claude and Gemini snapshots and optional Dot activity (requires AI Meter app) | ICoraSanI
```

4. In your fork, choose **Contribute → Open pull request**. Check the base is `HuhDept/WinRust:main` and the head is your `add-ai-meter` branch. **Files changed** should show only `mods/ai-meter.rhai` and `mods/index.txt`.
5. Use **Add AI Meter widget** as the title. Copy the contents of `winrust-submission/PR.md` into the description. Confirm the companion download is public, then submit. WinRust checks the catalog and scripts. Its moderators review, merge and sign accepted mods. Leave the verification files alone.

**Optional Git shortcut** for steps 2 and 3. In a clean clone of your fork on the new branch, run `git apply --check "PATH/TO/winrust-submission/ai-meter.patch"` with the actual path. If it passes, run the same command without `--check`, review the diff, add both files, commit and push. If the catalog has changed and the patch fails, use the manual instructions above.

## Build from source

Use stable Rust MSVC on Windows x64, Visual Studio C++ Build Tools and the Windows SDK. Run these commands from the project root.

```powershell
cargo fmt --check
cargo clippy --locked --all-targets
cargo test --locked --release
cargo build --locked --release
```

The output is `target\release\AIMeter.exe`. The GitHub Actions workflow also builds a Windows artifact. Tests use sample data. To check the installed service with a fresh signed-out profile, run `cargo test --locked --release installed_service -- --ignored`.

[App server protocol](https://learn.chatgpt.com/docs/app-server) · [Shared usage limits](https://help.openai.com/en/articles/20001625-understanding-chatgpt-and-codex-shared-usage-limits) · [Dot controls](https://learn.chatgpt.com/docs/dots/controls)

Independent project. No affiliation with OpenAI or WinRust.
