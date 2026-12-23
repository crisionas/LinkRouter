# Changelog

All notable changes to this project are written here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). The project follows
[Semantic Versioning](https://semver.org/).

## [0.1.0] - 2026-12-23

### Added

- Settings window with a list of browsers and profiles, a page of rules and options for each one, and a General
  page.
- Rule types: Link contains, Domain contains, Path contains, Clicked in app and Window title contains. Rules
  use plain text or a regular expression (`regex:`), both case-insensitive.
- Priority by order of the browser list. A fallback browser for links that match no rule.
- Picker at the cursor for links that match no rule. Choose with the keys 1 to 9 or a click. Hold Shift while you
  choose to add a rule for the site. Hold Shift while you click a link to force the picker.
- Private window and extra arguments for each browser.
- Link cleaning: removes tracking parameters and opens the real target of Outlook Safe Links, Teams and Google
  redirect links.
- Support for any browser installed on Windows. Chromium and Firefox profiles show by name. Chromium profiles
  show their profile picture. A browser that LinkRouter cannot find can be added by hand.
- Rescan button, and the browser list refreshes when the settings window gets focus.
- Light, dark and system themes.
- Test a link: shows where a link would open.
- Per-user installer (`LinkRouter-v<version>-setup.exe`) that installs the .NET 10 Desktop Runtime when it is
  missing, an MSI (`LinkRouter-v<version>-x64.msi`) and a portable zip (`LinkRouter-v<version>-win-x64.zip`).
- The fallback browser is shown in bold with a green dot in the browser list.
- A hint and a troubleshooting section for Teams and Outlook, which can open links in Edge themselves.
- Command line: `<url>`, `--pick`, `--which`, `--register` and `--unregister`.
