# Security policy

## Supported versions

Only the latest release gets security fixes. Update to the latest release from the
[Releases page](https://github.com/crisionas/LinkRouter/releases).

## Report a vulnerability

Do not open a public issue for a security problem.

1. Go to the [Security tab](https://github.com/crisionas/LinkRouter/security) of the repository.
2. Click **Report a vulnerability**. This uses GitHub private vulnerability reporting.
3. Describe the problem. Include the steps to repeat it, the LinkRouter version and your Windows version.

You will get an answer as soon as the maintainer can read the report. The maintainer will tell you when a fix
is ready and will credit you if you want.

## What LinkRouter does

This list helps you judge a report:

- LinkRouter makes no network calls and has no telemetry.
- LinkRouter writes registry keys only under `HKEY_CURRENT_USER`.
- LinkRouter writes files only in `%APPDATA%\LinkRouter` (`settings.json` and `linkrouter.log`).
- LinkRouter reads the links that other apps pass to it. It starts only the browsers that you set up.
