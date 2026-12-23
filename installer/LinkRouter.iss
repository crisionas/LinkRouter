; Builds LinkRouter-v<version>-setup.exe from the output of `dotnet publish`.
;   dotnet publish src/LinkRouter -c Release -o publish -p:Version=0.1.0
;   iscc /DAppVersion=0.1.0 installer\LinkRouter.iss

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#define PublishDir "..\publish"
; Microsoft's link to the latest 10.0 patch of the runtime.
#define RuntimeUrl "https://aka.ms/dotnet/10.0/windowsdesktop-runtime-win-x64.exe"
#define RuntimeFile "windowsdesktop-runtime-win-x64.exe"

[Setup]
; Never change the AppId: Windows uses it to find the installed copy on upgrade and uninstall.
AppId={{4244F80C-8396-421A-9FC7-6B5A574DE232}
AppName=LinkRouter
AppVersion={#AppVersion}
AppVerName=LinkRouter {#AppVersion}
AppPublisher=crisionas
AppPublisherURL=https://github.com/crisionas/LinkRouter
AppSupportURL=https://github.com/crisionas/LinkRouter/issues
AppUpdatesURL=https://github.com/crisionas/LinkRouter/releases
VersionInfoVersion={#AppVersion}
; Per-user: no admin rights, and Windows lets each user pick their own default browser anyway.
PrivilegesRequired=lowest
DefaultDirName={autopf}\LinkRouter
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
WizardStyle=modern
SetupIconFile=..\src\LinkRouter\Assets\LinkRouter.ico
UninstallDisplayIcon={app}\LinkRouter.exe
UninstallDisplayName=LinkRouter
LicenseFile=..\LICENSE
OutputDir=..\artifacts
OutputBaseFilename=LinkRouter-v{#AppVersion}-setup
Compression=lzma2
SolidCompression=yes
CloseApplications=yes

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\LinkRouter"; Filename: "{app}\LinkRouter.exe"; Comment: "Choose which browser opens each link"

[Run]
Filename: "{app}\LinkRouter.exe"; Parameters: "--register"; StatusMsg: "Registering LinkRouter as a browser..."; Flags: runhidden waituntilterminated
Filename: "{app}\LinkRouter.exe"; Description: "Open LinkRouter"; Flags: postinstall nowait skipifsilent
Filename: "ms-settings:defaultapps?registeredAppUser=LinkRouter"; Description: "Make LinkRouter the default browser"; Flags: postinstall shellexec nowait skipifsilent

[UninstallRun]
Filename: "{app}\LinkRouter.exe"; Parameters: "--unregister"; RunOnceId: "Unregister"; Flags: runhidden waituntilterminated

[Code]
function DesktopRuntimeInstalled: Boolean;
var
  Found: TFindRec;
begin
  Result := FindFirst(ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App\10.*'), Found);
  if Result then
    FindClose(Found);
end;

var
  DownloadPage: TDownloadWizardPage;

function InitializeSetup: Boolean;
begin
  Result := DesktopRuntimeInstalled or not WizardSilent;
  if not Result then
    Log('The .NET 10 Desktop Runtime is not installed. Install it first, then run setup again.');
end;

procedure InitializeWizard;
begin
  DownloadPage := CreateDownloadPage(SetupMessage(msgWizardPreparing), SetupMessage(msgPreparingDesc), nil);
end;

function UpdateReadyMemo(Space, NewLine, MemoUserInfoInfo, MemoDirInfo, MemoTypeInfo, MemoComponentsInfo,
  MemoGroupInfo, MemoTasksInfo: String): String;
begin
  Result := MemoDirInfo;
  if not DesktopRuntimeInstalled then
    Result := Result + NewLine + NewLine + 'Also downloads and installs:' + NewLine + Space +
      '.NET 10 Desktop Runtime (x64), from Microsoft. Windows asks for admin rights.';
end;

function InstallDesktopRuntime: Boolean;
var
  ResultCode: Integer;
begin
  DownloadPage.Clear;
  DownloadPage.Add('{#RuntimeUrl}', '{#RuntimeFile}', '');
  DownloadPage.Show;
  try
    try
      DownloadPage.Download;
    except
      if not DownloadPage.AbortedByUser then
        SuppressibleMsgBox('Could not download the .NET 10 Desktop Runtime: ' + GetExceptionMessage,
          mbError, MB_OK, IDOK);
      Result := False;
      Exit;
    end;
  finally
    DownloadPage.Hide;
  end;

  // ShellExec, not Exec: the runtime installer needs admin rights and only ShellExec shows the UAC prompt.
  ShellExec('', ExpandConstant('{tmp}\{#RuntimeFile}'), '/install /passive /norestart', '', SW_SHOW,
    ewWaitUntilTerminated, ResultCode);
  Result := DesktopRuntimeInstalled;
  if not Result then
    SuppressibleMsgBox('The .NET 10 Desktop Runtime was not installed (code ' + IntToStr(ResultCode) + ').' + #13#10 +
      'Install it from https://dotnet.microsoft.com/download/dotnet/10.0, then run setup again.',
      mbError, MB_OK, IDOK);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if (CurPageID = wpReady) and not DesktopRuntimeInstalled then
    Result := InstallDesktopRuntime;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  SettingsDir: String;
begin
  if CurUninstallStep <> usPostUninstall then
    Exit;

  SettingsDir := ExpandConstant('{userappdata}\LinkRouter');
  if not DirExists(SettingsDir) then
    Exit;

  if UninstallSilent then
    Exit;

  if MsgBox('Delete your LinkRouter settings and rules too?' + #13#10 + SettingsDir,
            mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
    DelTree(SettingsDir, True, True, True);
end;
