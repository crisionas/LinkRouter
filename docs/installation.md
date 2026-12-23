# Installation

## Requirements

- Windows 10 or 11, x64
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64). When it is missing, setup
  downloads it from Microsoft and installs it. Windows asks for admin rights for that step only.

## Install with setup (recommended)

1. Download `LinkRouter-v<version>-setup.exe` from
   [Releases](https://github.com/crisionas/LinkRouter/releases/latest).
2. Run it. Setup installs LinkRouter for the current user only and needs no admin rights, unless it has to
   install the .NET runtime first.
   - Windows may show **Windows protected your PC**, because the installer is not code-signed. Click
     **More info**, then **Run anyway**.
3. Finish setup with **Open LinkRouter** and **Make LinkRouter the default browser** selected. The settings
   window opens, and so does the Windows Settings page for LinkRouter.
4. In Windows Settings, click **Set default** at the top.
5. In LinkRouter, pick a browser on the left and add its rules. See the [user guide](user-guide.md).
6. If you use Teams or Outlook, set them to open links in the default browser. Otherwise they open links in Edge
   and skip LinkRouter. See [Troubleshooting](troubleshooting.md#links-from-teams-or-outlook-open-in-edge).

Windows lets only the user change the default browser. That is why step 4 is done by hand. To do it later,
click **Make default…** under **General**.

### What setup does

| What | Where |
|---|---|
| Program files | `%LOCALAPPDATA%\Programs\LinkRouter` |
| Start menu shortcut | **LinkRouter** |
| Browser registration (same as `LinkRouter.exe --register`) | `HKCU\Software\Clients\StartMenuInternet\LinkRouter`, `HKCU\Software\Classes\LinkRouterURL`, `HKCU\Software\RegisteredApplications` |
| Uninstall entry | **Settings → Apps → Installed apps** |

Settings and rules are not in the program folder. They live in `%APPDATA%\LinkRouter\settings.json`.

### Silent install

```powershell
.\LinkRouter-v0.1.0-setup.exe /VERYSILENT /SUPPRESSMSGBOXES
```

A silent install fails when the .NET 10 Desktop Runtime is missing. You still have to pick LinkRouter as the
default browser by hand.

## Update

Run the setup for the new version. It replaces the program files and keeps your settings. LinkRouter does not
check for updates by itself; watch the repository's releases on GitHub to be told about new versions.

## Uninstall

1. Open **Settings → Apps → Installed apps**, find **LinkRouter** and click **Uninstall**.
2. Choose whether to delete your settings and rules too.
3. Pick another default browser in Windows Settings.

Uninstall removes the browser registration. Windows then falls back to another browser for links.

## Install with the MSI

Use `LinkRouter-v<version>-x64.msi` when you deploy with tools that expect an MSI, such as Intune or `msiexec`.
It installs to the same folder as setup, for your user only, without admin rights, and registers LinkRouter as a
browser the same way.

Unlike setup, the MSI does not install the .NET 10 Desktop Runtime. When the runtime is missing it stops and says
where to get it. Install the [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)
first.

```powershell
msiexec /i LinkRouter-v0.1.0-x64.msi /qn
```

Then pick LinkRouter as the default browser under **General → Make default…**. To update, run the MSI of the new
version. To uninstall, use **Settings → Apps → Installed apps** or `msiexec /x LinkRouter-v0.1.0-x64.msi /qn`;
your settings in `%APPDATA%\LinkRouter` stay.

Use either setup or the MSI, not both: they install to the same folder.

## Portable zip

Use the zip when you do not want an installer.

1. Download `LinkRouter-v<version>-win-x64.zip` from
   [Releases](https://github.com/crisionas/LinkRouter/releases/latest).
2. Unzip it to a folder that stays put, for example `D:\Tools\LinkRouter`.
3. Run `LinkRouter.exe`. Under **General**, click **Make default…**, then click **Set default** in Windows
   Settings. Add your rules.

**Make default…** registers the exe from where it runs. If you move the folder, click **Make default…** again.

To remove the portable copy, click **Remove** under **General**, pick another default browser, then delete the
folder and `%APPDATA%\LinkRouter`.

## Build from source

See [CONTRIBUTING](../CONTRIBUTING.md).
