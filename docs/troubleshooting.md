# Troubleshooting

Find your problem below. To install LinkRouter, see [installation.md](installation.md). For all settings, see the
[user guide](user-guide.md).

## A link opens in the wrong browser

1. Open LinkRouter. Go to **General**. Paste the link in **Test a link**. The result shows which browser opens
   and which rule matched.
2. Or run this command in PowerShell:

   ```powershell
   & "$env:LOCALAPPDATA\Programs\LinkRouter\LinkRouter.exe" --which "https://acme.example.com/page" | Out-String
   ```

3. Check these causes:
   - Rules are checked in the order of the browser list. The first match wins. Another browser higher in the
     list can match first.
   - The rule type is wrong. **Domain contains** checks only the host name. **Link contains** checks the whole
     link.
   - Clean links changed the link. Rules match the cleaned link. The test shows it.
   - The link has no match, so the fallback browser opened it. Check **Use when no rule matches**.
   - **Clicked in app** needs the process name without `.exe` (for example `outlook`). **Test a link** cannot
     test it.

## Links from Teams or Outlook open in Edge

Teams and Outlook can open links in Microsoft Edge themselves. Then the click never reaches Windows or LinkRouter,
and **Test a link** still shows the right browser. Set each app to use the default browser:

- **Teams**: **⋯ → Settings → Files and links**. Under **Link open preference** (or **Open links in**), pick
  **Default browser**. Restart Teams.
- **Outlook (classic)**: **File → Options → Advanced**. Set **Open hyperlinks from Outlook in** to
  **Default browser**.
- **Outlook (new)**: **Settings → General → Files and links**. Set **Open hyperlinks from Outlook in** to
  **Default browser**.

If the option is greyed out, your organization sets it by policy. Ask your IT admin, or copy the link and open it
from another app.

## Windows keeps resetting the default browser, or LinkRouter is not in the default apps list

Windows lets only you change the default browser. LinkRouter cannot set it for you.

1. Open LinkRouter and go to **General**.
2. Click **Make default…**.
3. Pick LinkRouter in the Windows Settings page that opens.

If LinkRouter is still not in the list:

- You may have moved or renamed the LinkRouter folder. The registration points to the old path. Click
  **Make default…** again from the new location.
- You may have clicked **Remove** under **General**. Click **Make default…** to register again.
- Another app may have changed the default. The status under **General** shows if LinkRouter is still the
  default. Pick LinkRouter again.

## A browser profile is missing

LinkRouter reads profiles from the browser files:

- Chromium browsers (Chrome, Edge, Opera, Vivaldi and others): the `Local State` file in the browser's
  `User Data` folder.
- Firefox: the `profiles.ini` file.

To fix it:

1. Click the rescan button (circular arrow) next to **Browsers**. The list also refreshes when the window gets
   focus.
2. Start the browser once, so that it writes the profile to its files.
3. If the browser is portable or not installed in the usual way, use **Add browser…**. LinkRouter adds it as
   one entry without profiles.

Other browsers open links in their last used profile.

## The Private window switch is disabled

LinkRouter does not know the private-window flag of this browser. LinkRouter knows the flag for Chromium
browsers, Edge, Opera and Firefox.

Find the flag in the browser's help. Type it in **Extra arguments**. For example, if the flag is `--private-mode`,
enter `--private-mode`.

## Windows shows "Windows protected your PC"

The installer is not signed. SmartScreen warns about files that it does not know.

1. Click **More info**.
2. Click **Run anyway**.

Download the installer only from the [Releases page](https://github.com/crisionas/LinkRouter/releases).

## LinkRouter does not start

LinkRouter needs the .NET 10 Desktop Runtime for Windows x64. Setup installs it, but the portable zip does not.

1. Install the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0).
2. Start LinkRouter again.

If it still does not start, read the log.

## Where is the log?

`%APPDATA%\LinkRouter\linkrouter.log`

LinkRouter writes a line with the time and the link, then the error, each time it fails. If a link does not
open and you see no error on screen, look here. If the file does not exist, no error happened.

## How do I reset the settings?

1. Close LinkRouter.
2. Open `%APPDATA%\LinkRouter`. The **Show in Explorer** button under **General** opens this folder.
3. Delete `settings.json` (or rename it to keep a copy).
4. Start LinkRouter. It starts with no rules.

If `settings.json` is damaged, LinkRouter cannot read it and the log shows the error. Delete the file to fix it.

Resetting the settings does not change the default browser. See above if you need to register again.
