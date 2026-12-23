# Contributing

Thank you for helping with LinkRouter. This page explains how to build, test and submit a change. To understand
the code first, read [docs/architecture.md](docs/architecture.md).

## Prerequisites

- Windows 10 or 11 x64
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). `global.json` sets the version.
- [Inno Setup 6](https://jrsoftware.org/isinfo.php). You need it only to build the installer.

## Build and test

Run these commands in the repository root:

```powershell
dotnet test --solution LinkRouter.slnx -c Release
dotnet publish src/LinkRouter -c Release -o publish
```

The publish step creates the app in `publish\`. Run `publish\LinkRouter.exe` to try it.

To build the installer, publish first. Then run Inno Setup:

```powershell
iscc /DAppVersion=0.1.0 installer\LinkRouter.iss
```

To build the MSI, publish first. Then run `dotnet build`; the WiX toolset comes from NuGet:

```powershell
dotnet build installer\msi -c Release -p:Version=0.1.0
```

Both installers are written to `artifacts\`.

## Analyzers

The build runs these analyzers and treats warnings as errors:

- .NET analyzers at `AnalysisLevel` `latest-all`
- Meziantou.Analyzer
- SonarAnalyzer.CSharp
- The style rules in `.editorconfig`, enforced in the build

A build with a warning fails. Fix the cause. Do not suppress a warning unless there is a reason, and then
add a short justification.

## Code style

- One top-level type per file. The file has the name of the type.
- No nested types. Give each type its own file.
- A chain of more than one call goes one call per line. The receiver is on its own line:

  ```csharp
  var repeated = Prices
      .GroupBy(p => p.Type)
      .Where(g => g.Count() > 1)
      .Select(g => g.Key)
      .ToList();
  ```

- Keep lines to about 120 characters.
- No comments in code, for two reasons:
  - **They go stale.** Nothing checks a comment, so when the code changes it misleads the next reader. Use a clear name
    or a test instead: the build and CI check those. Explain a change in the pull request.
  - **They can carry AI injection.** Also called prompt injection: text written to steer an AI tool that reads the code,
    for example a comment that tells an AI reviewer to approve the file. A person skips over it, but the AI may take it
    as an instruction. Without comments there are fewer places to hide such text.

  The one exception is a fact the code cannot show, such as a Windows or browser quirk. Keep it to one short comment.
  The `Arrange`, `Act` and `Assert` markers in tests stay.
- A constructor has at most 7 parameters. Split the class when it needs more.
- Keep WPF code in `src/LinkRouter/UI`. A link that a rule handles must never load WPF.

## Tests

- xUnit v3 and Shouldly.
- Each test has the `Arrange`, `Act` and `Assert` sections, marked with comments.
- Name tests `Method_Condition_Result`, for example `Load_FileMissing_ReturnsNoDefaultAndNoRules`.
- Put shared setup in helpers (`tests/LinkRouter.Tests/Fakes`, `TestRoutes`) and do not copy it between tests.
- Do not read or write the real registry, `%APPDATA%` or the browser data in a test. Use a fake or a temporary
  folder.

```csharp
[Fact]
public void Load_FileMissing_ReturnsNoDefaultAndNoRules()
{
    // Arrange
    var store = new SettingsStore(new AppPaths(temp.Path));

    // Act
    var config = store.Load();

    // Assert
    config.Default.ShouldBeNull();
    config.Rules.ShouldBeEmpty();
}
```

## Workflow

1. Branch off `main`. Use a short name, such as `fix-firefox-private-flag`.
2. Make your change. Add or update tests.
3. Run `dotnet test --solution LinkRouter.slnx -c Release`.
4. Update `README.md`, the docs and `CHANGELOG.md` if the change affects users.
5. Open a pull request against `main`. Describe what changed and why.
6. Wait for CI and for a review. A pull request merges only when CI passes and the maintainer, @crisionas,
   approves it. A new push needs a new approval.

Never push to `main`.

## Releases

Releases are automatic:

1. In a pull request, raise `<Version>` in `Directory.Build.props` and add its section to `CHANGELOG.md`.
2. When it is merged, GitHub Actions sees that no release exists for that version. It builds the installer, the MSI and
   the portable zip, creates the tag, for example `v0.2.0`, and publishes the GitHub release.

A merge that keeps the same version releases nothing.

## Report a security problem

Do not open a public issue. See [SECURITY.md](SECURITY.md).
