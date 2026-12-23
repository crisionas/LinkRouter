# User guide

This guide explains the LinkRouter settings window, the rules, the picker and the command line.
To install LinkRouter, see [installation.md](installation.md). If something goes wrong, see
[troubleshooting.md](troubleshooting.md).

## How LinkRouter works

When you click a link in another app, Windows starts LinkRouter with the link. LinkRouter does these steps:

1. It cleans the link (if **Clean links** is on).
2. It checks your rules, from the first browser in the list to the last.
3. It opens the link in the browser and profile of the first rule that matches.
4. If no rule matches, it uses the browser marked **Use when no rule matches**. If there is none, it shows the
   picker.
5. It exits. Nothing stays in the background.

## The settings window

Start `LinkRouter.exe` (or the Start menu shortcut) to open the settings window. Changes save as you type.

### Browsers and profiles (left side)

The left side lists every browser and profile that LinkRouter finds. Chromium browsers (Chrome, Edge, Opera,
Vivaldi and others) and Firefox show one entry for each profile. Chromium profiles show their profile picture.
Other browsers show one entry.

- **Rescan button** (the circular arrow next to **Browsers**). Looks for browsers and profiles again.
- **Automatic refresh.** The list also refreshes each time the settings window gets focus. A new browser or
  profile appears. A removed one disappears.
- **Kept entries.** An entry that is gone stays in the list while it has rules or is the fallback. This way
  you do not lose the rules. A browser that is not found shows "(not found)" in its name.
- **Add browser…** (bottom). Choose an `.exe` file for a browser that LinkRouter cannot find, such as a portable
  browser. An added browser has a **Remove** button on its page.
- **General** (bottom). Opens the General page.

Internet Explorer is not listed.

### Browser page (right side)

Select a browser or profile to see its page.

#### Rules

Each rule has a type, a text, and a button to remove it. Click **Add rule** to add one. If a rule has no text,
it is not saved and it never matches. See [Rule types](#rule-types).

If the text is not a valid regular expression, the page shows a red message. LinkRouter does not save any
changes until you fix it.

#### Use when no rule matches

This switch makes the browser the fallback. Links that match no rule open here. Only one browser can be the
fallback. If you turn it on for one browser, it turns off for the others. If no browser is the fallback,
LinkRouter shows the picker.

#### Private window

Opens links in a private window. LinkRouter knows the flag for Chromium browsers, Edge, Opera and Firefox.
For any other browser, the switch is off and disabled. Use **Extra arguments** instead.

#### Extra arguments

Text that LinkRouter passes to the browser before the link, for example `--new-window`. Separate arguments with
spaces. Use double quotes around a value that has spaces.

**Private window** and **Extra arguments** apply to all rules of that browser, and to the fallback.

### General page

| Setting | What it does |
|---|---|
| Theme | **System**, **Light** or **Dark**. System follows the Windows app theme. |
| Default browser | Shows if LinkRouter is your default browser. **Make default…** registers LinkRouter and opens the Windows default apps page. **Remove** removes the registration. |
| Clean links | Cleans each link before LinkRouter matches rules. See [Link cleaning](#link-cleaning). |
| Choose each time | Information only. Hold Shift while you click a link to see the picker. |
| Test a link | Paste a link to see where it would open and why. |
| Settings file | Shows the path of `settings.json`. **Show in Explorer** opens the folder. |

**Make default…** cannot set the default for you. Windows lets only you change the default browser. Pick
LinkRouter in the Windows page that opens. When you come back to the window, the status updates.
**Make default…** is hidden when LinkRouter is already the default.

Teams and Outlook can open links in Edge themselves and skip LinkRouter. Set them to open links in the default
browser; see [Troubleshooting](troubleshooting.md#links-from-teams-or-outlook-open-in-edge).

**Test a link** uses the same cleaning and rules as a real click. It does not know which app you clicked in.
Rules of the type **Clicked in app** and **Window title contains** never match in the test.

## Rule types

| Type | Matches against | Example text |
|---|---|---|
| Link contains | The whole link | `acme.sharepoint.com` |
| Domain contains | The host name only | `acme.atlassian.net` |
| Path contains | The path and query, without the host | `/projects/` |
| Clicked in app | The process name of the window you clicked in | `outlook`, `slack` |
| Window title contains | The title of the window you clicked in | `Contoso` |

For **Clicked in app**, use the process name without `.exe`. LinkRouter reads the foreground window when it
starts, so the app is the one where you clicked the link.

### Plain text and regular expressions

- Plain text matches when the link (or domain, path, app, title) contains the text.
- Text that starts with `regex:` is a .NET regular expression. It matches when the expression finds a match
  anywhere in the text. Use `^` and `$` to anchor it.
- Both kinds ignore case.
- A regular expression that runs longer than one second counts as no match.

Example regular expression: `regex:^https://dev\.azure\.com/contoso/`

### Priority

LinkRouter checks the browsers in the order of the left list. The first rule that matches wins. This means the
browser higher in the list wins when rules of two browsers match. Inside one browser, rules are checked from top
to bottom.

The list is sorted by name. Browsers that you added with **Add browser…** come last. The window has no way to
move an entry.

## The picker

The picker is a small window next to the mouse cursor. It lists all browsers and profiles. It shows when:

- no rule matches and no browser is the fallback, or
- you hold Shift while you click the link, or
- you run `LinkRouter.exe --pick <url>`.

| Action | Result |
|---|---|
| Press 1 to 9 | Opens the link in that entry. Only the first nine entries have a number. |
| Click an entry | Opens the link in that entry. |
| Enter | Opens the link in the highlighted entry. The first entry is highlighted at the start. |
| Hold Shift while you choose | Opens the link and adds a **Domain contains** rule for the site of the link. |
| Esc | Closes the picker. The link does not open. |
| Click outside the picker | Closes the picker. The link does not open. |

The rule that Shift adds goes at the end of the rules of that browser. You can see and change it in the
settings window.

## Link cleaning

When **Clean links** is on, LinkRouter changes the link before it matches rules and before it opens the link.

**Unwrap redirect links.** LinkRouter opens the real target of these links:

- Outlook Safe Links (host ends with `.safelinks.protection.outlook.com`): the `url` value.
- Teams (`statics.teams.cdn.office.net`): the `url` value.
- Google redirects (`google.com/url` and `www.google.com/url`): the `q` value.

LinkRouter unwraps up to three levels. It unwraps only when the target is an `http` or `https` link.

**Remove tracking parameters.** LinkRouter removes these query parameters:

- Every parameter that starts with `utm_`.
- `fbclid`, `gclid`, `dclid`, `gbraid`, `wbraid`, `msclkid`, `yclid`, `mc_cid`, `mc_eid`, `igshid`, `_hsenc`,
  `_hsmi`, `mkt_tok`.

All other parameters and the `#fragment` stay. If no parameter is left, LinkRouter also removes the `?`.

Rules match against the cleaned link. The picker and `--which` show the cleaned link.

## Command line

| Command | What it does |
|---|---|
| `LinkRouter.exe` | Opens the settings window. |
| `LinkRouter.exe <url>` | Opens the link by your rules. |
| `LinkRouter.exe --pick <url>` | Shows the picker for the link. |
| `LinkRouter.exe --which <url>` | Prints where the link would open. Does not open it. |
| `LinkRouter.exe --register` | Registers LinkRouter as a browser for the current user and opens the Windows default apps page. |
| `LinkRouter.exe --unregister` | Removes the registration. |

`LinkRouter.exe` is a windowed app. In PowerShell, pipe `--which` through `Out-String` to see the output:

```powershell
.\LinkRouter.exe --which "https://acme.atlassian.net/browse/ABC-1" | Out-String
```

The output is the browser path and the arguments. If the picker would show, the output starts with
`(asks which browser)`.

## Files and folders

LinkRouter keeps its files in `%APPDATA%\LinkRouter`:

| File | Content |
|---|---|
| `settings.json` | Your settings. |
| `linkrouter.log` | Errors. LinkRouter writes to it only when something fails. |

LinkRouter writes registry keys only under `HKEY_CURRENT_USER`.

## The settings.json format

You can edit `settings.json` by hand. Close the settings window first, because it overwrites the file when you
change a setting. Names are case sensitive. Values for enums are strings.

```json
{
  "Default": {
    "BrowserPath": "C:\\Program Files\\Fabrikam\\Browser\\Application\\fabrikam.exe",
    "Profile": "Default",
    "Kind": "Chromium",
    "Private": false,
    "ExtraArguments": null
  },
  "Rules": [
    {
      "Pattern": "acme.atlassian.net",
      "Target": {
        "BrowserPath": "C:\\Program Files\\Contoso\\Browser\\Application\\contoso.exe",
        "Profile": "Profile 1",
        "Kind": "Chromium",
        "Private": false,
        "ExtraArguments": null
      },
      "On": "Host"
    }
  ],
  "Browsers": [],
  "CleanLinks": true,
  "Theme": "System"
}
```

| Key | Meaning |
|---|---|
| `Theme` | `System`, `Light` or `Dark`. |
| `CleanLinks` | `true` or `false`. |
| `Default` | The fallback browser (a route). Left out to show the picker. |
| `Rules` | The rules. Each has `Pattern`, `Target` (a route) and `On`. |
| `Browsers` | Routes of browsers you added with **Add browser…**. May be left out. |

`On` is one of `Url` (Link contains), `Host` (Domain contains), `Path`, `App` and `WindowTitle`. If `On` is
missing, it is `Url`.

A route has these keys:

| Key | Meaning |
|---|---|
| `BrowserPath` | Full path of the browser `.exe`. |
| `Profile` | The Chromium profile folder (such as `Default` or `Profile 1`) or the Firefox profile name. Left out for other browsers. |
| `Kind` | `Chromium`, `Firefox` or `Other`. |
| `Private` | `true` to open a private window. |
| `ExtraArguments` | Extra arguments. Left out when there are none. |

Files from older versions load with default values for keys that are missing.
