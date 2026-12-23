<div align="center">

<img src="docs/images/icon.png" alt="" width="96">

# LinkRouter

**Open every link in the right browser and profile, automatically.**

Created and maintained by [Cristian Ionaș](https://github.com/crisionas)

[![CI](https://github.com/crisionas/LinkRouter/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/crisionas/LinkRouter/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/crisionas/LinkRouter)](https://github.com/crisionas/LinkRouter/releases/latest)
![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

[Download](https://github.com/crisionas/LinkRouter/releases/latest) ·
[User guide](docs/user-guide.md) ·
[Troubleshooting](docs/troubleshooting.md) ·
[Contributing](CONTRIBUTING.md)

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/images/settings-dark.png">
  <img src="docs/images/settings-light.png" width="760"
       alt="The settings window: browser profiles on the left, the rules and options of the selected one on the right">
</picture>

</div>

## Why

You use one PC for everything, with a browser profile for each part of your life: personal, work, maybe a side project.
Windows knows only one default browser, though. Click a work link in Teams or Slack and it opens in whichever profile you
used last, often the one signed in to the wrong account. So you copy the link, switch profiles and paste it. Again.

LinkRouter takes the place of the default browser and opens each link where it belongs: `acme.atlassian.net` in your work
profile, `github.com` in your side project profile, everything else in your personal one.

```mermaid
flowchart LR
    click([You click a link]) --> clean[Clean the link]
    clean --> rules{Does a rule match?}
    rules -- yes --> profile[Its browser and profile]
    rules -- no --> fallback{Fallback browser set?}
    fallback -- yes --> default[The fallback browser]
    fallback -- no --> picker[The picker asks you]
```

## Features

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/images/picker-dark.png">
  <img src="docs/images/picker-light.png" width="330" align="right"
       alt="The picker: a small list of browser profiles, numbered 1 to 4, for the link you clicked">
</picture>

**Routing**

- **Rules per browser.** Match on the link, its domain or path, the app you clicked it in, or that app's window
  title. Use plain text or a regular expression.
- **The right profile.** Chromium browsers (Chrome, Edge, Opera, Vivaldi and others) and Firefox list their profiles
  by name.
- **Any browser.** Every browser installed on Windows is listed. Add a portable one, such as Tor Browser, by hand.
- **Ask when unsure.** A link that matches no rule can open a small picker at the cursor. Hold Shift while you click a
  link to get the picker even when a rule matches.

**Links**

- **Clean links.** Tracking parameters such as `utm_source` are removed. Outlook Safe Links, Teams and Google redirect
  links open their real target.
- **Private windows and extra arguments**, set for each browser.
- **Try before you click.** Paste a link under **General** to see where it would open, and why.

**On your PC**

- **Light.** Nothing runs in the background. LinkRouter starts on a click, opens the browser and exits (about 0.1 s
  and under 30 MB while it runs).
- **Private.** No network access, no telemetry. Settings stay in `%APPDATA%\LinkRouter`.
- **Light or dark**, following Windows or your choice.

## Install

Needs Windows 10 or 11 (x64).

1. Download `LinkRouter-v<version>-setup.exe` from
   [Releases](https://github.com/crisionas/LinkRouter/releases/latest) and run it. It installs for your user only, and
   adds the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) if it is missing.
2. Pick a browser on the left and add its rules. Turn on **Use when no rule matches** for the browser that should get
   every other link, or leave it off everywhere to be asked each time.
3. Under **General**, click **Make default…** and pick LinkRouter in the Windows Settings page that opens. Windows
   lets only you change the default browser, so this step is done by hand.

> [!NOTE]
> The installer is not code-signed, so Windows may show **Windows protected your PC**. Click **More info**, then
> **Run anyway**.

> [!IMPORTANT]
> Teams and Outlook can open links in Edge themselves and skip LinkRouter. Set them to use the default browser: see
> [Troubleshooting](docs/troubleshooting.md#links-from-teams-or-outlook-open-in-edge).

The MSI, the portable zip, silent install, updates and uninstall are in [Installation](docs/installation.md).

## Rules by example

| Browser | When | Text |
|---|---|---|
| Chrome — Work | Domain contains | `acme.atlassian.net` |
| Chrome — Work | Link contains | `regex:^https://dev\.azure\.com/acme/` |
| Chrome — Work | Clicked in app | `ms-teams` |
| Chrome — Projects | Domain contains | `github.com` |
| Edge — Family | Window title contains | `School` |

Matching ignores case. When rules for two browsers match, the browser higher in the list wins. The
[user guide](docs/user-guide.md#rule-types) covers every rule type, the picker, the
[command line](docs/user-guide.md#command-line) and the [settings file](docs/user-guide.md#the-settingsjson-format).

## Build from source

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
dotnet test --solution LinkRouter.slnx
dotnet publish src/LinkRouter -c Release -o publish
```

## Contributing

Bug reports and pull requests are welcome. [Contributing](CONTRIBUTING.md) covers the build, the code style and the
pull request steps, and [Architecture](docs/architecture.md) explains how the code fits together. Report security
problems privately, as described in [Security](SECURITY.md). Changes are listed in the [Changelog](CHANGELOG.md).

## License

[MIT](LICENSE) © [Cristian Ionaș](https://github.com/crisionas)
