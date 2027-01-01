# ProjectNoctis

## Deployment

The bot runs on `mendicant.com` (Ubuntu 24.04, x64) as the user `jason`, from `~/rikku-net10`. It runs in a `screen` session, started by hand. Packages are framework-dependent and use the server's ASP.NET Core 10 runtime, installed from Ubuntu's `aspnetcore-runtime-10.0` package.

`~/rikkubot` holds the previous .NET 5 version of the bot. It is kept as a fallback and is no longer deployed to.

Your PC is also named `mendicant`, so always use the full name `mendicant.com` for `scp` and `ssh`. A bare `mendicant` connects to the PC itself.

### Package

From the repo root on Windows:

```
pwsh deploy/package.ps1
```

This publishes a Release build for `linux-x64` into `publish/` and creates `rikku.tgz` in the repo root. Both are git-ignored and should never be committed.

`UtilFiles/alias.txt` and `UtilFiles/settings.txt` are left out of the package, because the bot edits them on the server. To deliberately replace the server's copies with the repo's, run `pwsh deploy/package.ps1 -IncludeUtilFiles`.

### Deploy

1. From your PC: `scp rikku.tgz jason@mendicant.com:~`
2. On the server, attach to the bot's `screen` session (`screen -r`) and stop it with Ctrl+C.
3. Extract over the bot's folder: `tar -xzf ~/rikku.tgz -C ~/rikku-net10`
4. Start the bot in the same session: `sh ~/rikku-net10/start.sh`, then detach with Ctrl+A, D.

Extracting over the folder is safe because the package never contains the server-only files below. It does contain the PC's copy of `GoogleApiWrapper/credentials.json`, which replaces the server's copy. The PC and the server use the same credentials, so if you change them in one place, update the other before deploying. Don't share `rikku.tgz`, because those credentials are in it. `start.sh` changes into the bot's folder first, because the bot reads its files relative to the working directory.

### Files that live only on the server

These are not in the repo or the package, so they must already be in `~/rikku-net10`:

- `token.json/`: the stored Google OAuth token.
- `UtilFiles/alias.txt` and `UtilFiles/settings.txt`: edited by the bot at runtime.

`GoogleApiWrapper/credentials.json` (the Google API client credentials) is git-ignored, so a fresh clone needs a copy of it before packaging.

The Discord bot token is hard-coded in `ProjectNoctis/Services/Concrete/BotServices/BotService.cs`, which is git-ignored. A fresh clone will not build without that file.
