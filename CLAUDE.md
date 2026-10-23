# ProjectNoctis

## Deployment

The bot runs on a Linux x64 server and is started by hand. Packages are framework-dependent, so the server needs the ASP.NET Core 10 runtime (`aspnetcore-runtime-10.0`).

### Package

From the repo root on Windows:

```
pwsh deploy/package.ps1
```

This publishes a Release build for `linux-x64` into `publish/` and creates `rikku.tgz` in the repo root. Both are git-ignored and should never be committed.

`UtilFiles/alias.txt` and `UtilFiles/settings.txt` are left out of the package, because the bot edits them on the server. To deliberately replace the server's copies with the repo's, run `pwsh deploy/package.ps1 -IncludeUtilFiles`.

### Deploy

1. Stop the running bot.
2. Copy `rikku.tgz` to the server (e.g. via `scp`).
3. Extract it into the bot's folder: `tar -xzf rikku.tgz -C <bot folder>`.
4. Start the bot from any directory: `sh <bot folder>/start.sh`.

`start.sh` changes into the bot's folder first, because the bot reads its files relative to the working directory.

### Files that live only on the server

These are not in the repo or the package, so they must already be in the bot's folder:

- `GoogleApiWrapper/credentials.json`: Google API client credentials.
- `token.json/`: the stored Google OAuth token.
- `UtilFiles/alias.txt` and `UtilFiles/settings.txt`: edited by the bot at runtime.

The Discord bot token is hard-coded in `ProjectNoctis/Services/Concrete/BotServices/BotService.cs`, which is git-ignored. A fresh clone will not build without that file.
