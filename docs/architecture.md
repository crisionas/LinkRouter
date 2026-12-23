# Architecture

This page is for contributors. For setup and code style, see [CONTRIBUTING.md](../CONTRIBUTING.md).

## Startup model

LinkRouter has no background process. Windows starts `LinkRouter.exe` on each link click. The app opens the
browser and exits. This keeps the start fast and the memory small.

WPF is heavy to load. A link that a rule handles must never load it. For this reason `Program` creates the
`System.Windows.Application` only inside two methods, `OpenSettings` and `ShowPicker`. Both have
`[MethodImpl(MethodImplOptions.NoInlining)]`. This stops the JIT from inlining them into `Main`, which would
load the WPF assemblies when `Main` starts.

Do not reference WPF types from `Main`, `Run` or `Open`.

## From click to browser

```text
link click
  -> LinkRouter.exe <url>
  -> Program.Main            builds the service provider, picks a command from args
  -> LinkOpener.Resolve
       -> ISettingsStore.Load
       -> LinkCleaner.Clean      (if CleanLinks)
       -> IClickOriginReader     foreground app, window title, Shift state
       -> Router.Pick            first matching Rule, else Config.Default
  -> Route found?
       yes -> Target(route, url) -> LinkOpener.Launch -> IProcessLauncher.Start(path, arguments)
       no  -> PickerWindow       (also when Shift is down) -> Launch after the user chooses
```

| Type | Job |
|---|---|
| `Program` | Parses the arguments (`--register`, `--unregister`, `--pick`, `--which`, or a URL). Logs unhandled errors to `linkrouter.log` and returns 1. |
| `LinkOpener` | Cleans the link, reads the click origin, asks the `Router` and launches a `Target`. |
| `Router` | Static. Matches rules by type. Plain text is a case-insensitive `Contains`. `regex:` text is a case-insensitive regular expression with a one-second timeout. |
| `Target` | A `Route` plus a URL. Builds the argument list: profile argument, extra arguments, private flag, URL. |
| `CommandLine` | Splits the extra arguments on spaces. Double quotes keep a value together. |
| `IProcessLauncher` | Starts the browser process. Tests replace it with a recording fake. |

When the Shift key is down, `LinkOpener.Resolve` returns no route, so the picker shows.

The private flag goes right before the URL, because Firefox reads the next argument as the page to open.

## Layers

The code is in three projects. Each one references only the one below it. Namespaces follow the folders, not the
project, so a type keeps its namespace when it moves between layers.

| Project | Layer | Content |
|---|---|---|
| `src/LinkRouter` | App | `Program`, the DI setup and `UI`: the settings window, the picker, themes, icons and view models. The only project with WPF. |
| `src/LinkRouter.Infrastructure` | Windows | Registry, files and Win32: `RegistryBrowserSource`, `BrowserCatalog`, `ChromiumProfiles`, `FirefoxProfiles`, `ClickOriginReader`, `NativeMethods`, `ProcessLauncher`, `DefaultBrowserRegistration`, `SettingsStore`, `AppPaths`. |
| `src/LinkRouter.Core` | Core | The model (`Config`, `Rule`, `Route`, `MatchOn`, `BrowserKind`, `AppTheme`, `ClickOrigin`), `Router`, `LinkCleaner`, `LinkOpener`, `Target`, `CommandLine`, and the interfaces the Windows layer implements. Targets plain `net10.0`, so it cannot call Windows APIs. |

Tests are in `tests/LinkRouter.Tests`. `InternalsVisibleTo` gives them access to the internal types.

## Dependency injection

`ServiceCollectionExtensions.AddLinkRouter` registers all services as singletons with
`Microsoft.Extensions.DependencyInjection`:

```csharp
services
    .AddSingleton(AppPaths.ForCurrentUser())
    .AddSingleton<ISettingsStore, SettingsStore>()
    .AddSingleton<IBrowserCatalog, BrowserCatalog>()
    .AddSingleton<IProcessLauncher, ProcessLauncher>()
    .AddSingleton<LinkOpener>();
```

The windows are not registered. `Program` creates them with `ActivatorUtilities.CreateInstance`, so the
container fills the constructor and the caller passes values such as the URL.

Each external effect (registry, files, process start, Win32) is behind an interface. Tests use fakes from
`tests/LinkRouter.Tests/Fakes`.

## Settings storage

- The file is `%APPDATA%\LinkRouter\settings.json`. `AppPaths` builds the paths.
- `ConfigJsonContext` is a source-generated `System.Text.Json` context. It writes indented JSON and writes enums
  as strings. This avoids reflection, which keeps the start fast.
- `SettingsStore.Save` writes to `settings.json.tmp` and then moves the file over `settings.json` in one step.
  A link clicked during a save never reads a half-written file.
- `Config` is a record with defaults for every field added after the first version (`Browsers`, `CleanLinks`,
  `Theme`). `MatchOn.Url` and `BrowserKind.Chromium` are the value 0. A file from an older version loads and
  gets the defaults.
- If the file is missing, `Load` returns a config with no default and no rules.

When you add a field to `Config` or `Route`, give it a default value and add a test like
`Load_FileSavedBeforeNewOptions_UsesTheirDefaults`.

## Theming

- `Light.xaml` and `Dark.xaml` define only the palette (brushes and colors).
- `Theme.xaml` defines the styles. It uses `DynamicResource` for every palette entry.
- Each window merges a palette as its first merged dictionary. `Themes.Apply` replaces that dictionary at
  run time. Because the styles use `DynamicResource`, the window updates at once.
- `AppTheme.System` reads `AppsUseLightTheme` under
  `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize`. The settings window applies the theme
  again each time it gets focus.
- `Themes.Apply` also sets the dark title bar with `DwmSetWindowAttribute`.

To add a color, add it to both palettes.

## Browser detection

`BrowserCatalog.Detect` builds the list for the settings window and the picker.

1. **Installed browsers.** `RegistryBrowserSource` reads `Clients\StartMenuInternet` from
   `HKCU`, `HKLM` and `HKLM\WOW6432Node`. It takes the name and the `shell\open\command` of each entry and skips
   entries whose file is missing. It skips LinkRouter itself, because routing a link back to LinkRouter would
   start it again for ever.
2. **Filtering.** `BrowserCatalog` skips `iexplore.exe` (Internet Explorer), removes duplicate paths, and sorts by
   name.
3. **Chromium profiles.** For an `...\Application\<exe>` path, the catalog looks for
   `User Data\Local State` under `%LOCALAPPDATA%` (and next to the install folder). `ChromiumProfiles` reads
   `profile.info_cache`. Edge keeps `Profile 1` as the `name` of a profile that the user never renamed. When
   `is_using_default_name` is true and `shortcut_name` is set, the shortcut name is the label.
4. **Firefox profiles.** `FirefoxProfiles` reads the `Name=` values of the `[Profile...]` sections in
   `%APPDATA%\Mozilla\Firefox\profiles.ini`.
5. **Other browsers.** One entry, no profile.
6. **Profile pictures.** Chromium browsers keep a `* Profile.ico` file in each profile folder (Chrome names it
   `Google Profile.ico`, Edge names it `Edge Profile.ico`). `BrowserIcons.FromFile` picks the smallest frame of at
   least 64 px. Without a picture, the icon of the browser `.exe` shows.

The profile argument is `--profile-directory=<folder>` for Chromium and `-P <name>` for Firefox.

Browsers that the user adds by hand are stored in `Config.Browsers`. The settings window and the picker add them
to the detected list.

## Registration

`DefaultBrowserRegistration.Register` writes keys only under `HKCU`: the `LinkRouterURL` class,
`Software\Clients\StartMenuInternet\LinkRouter` with its `Capabilities`, and a value in
`Software\RegisteredApplications`. `Unregister` deletes them. `IsDefault` reads the user choice for `https`
(`UserChoiceLatest` on Windows 11 24H2 and later, else `UserChoice`).

Windows allows only the user to pick the default browser. `OpenDefaultAppsSettings` opens the Settings page.
