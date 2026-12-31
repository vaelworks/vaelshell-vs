# VaelShell (`vsh`) for Visual Studio

Visual Studio 2022/2026 (17.0–19.0, amd64 + arm64) extension for
[VaelShell](https://github.com/vaelworks/vaelshell) (`.vsh` / `.vash` / `.vshm` scripts):
bundled TextMate syntax highlighting **plus** a Language Server client
(`ILanguageClient`) that spawns `vsh lsp` for diagnostics, completions, hover,
and document symbols.

This repository is the standalone home of the Visual Studio integration. In
the main VaelShell repo it is consumed as the
`editors/visual-studio` git submodule:
[`vaelworks/vaelshell-vs-plugin`](https://github.com/vaelworks/vaelshell-vs-plugin).

## What you get

| Piece | File | Role |
| --- | --- | --- |
| Content type | `src/VaelShell.VS/VaelShellContentDefinition.cs` | Exports the `vaelshell` content type (based on `CodeRemoteContentDefinition`) and maps `.vsh` / `.vash` / `.vshm` to it. |
| Language client | `src/VaelShell.VS/VaelShellLanguageClient.cs` | `[ContentType("vaelshell")] [Export(typeof(ILanguageClient))]`; spawns `vsh lsp` (or `%VSH_LSP_PATH%`) over redirected stdin/stdout. |
| TextMate grammar | `src/VaelShell.VS/Grammars/vaelshell.tmLanguage.json` | Verbatim copy of `editors/vscode/syntaxes/vaelshell.tmLanguage.json` from the main repo. |
| Language configuration | `src/VaelShell.VS/Grammars/language-configuration.json` | Verbatim copy of `editors/vscode/language-configuration.json` from the main repo. |
| Grammar registration | `src/VaelShell.VS/Grammars/vaelshell.pkgdef` | Registers `[$RootKey$\TextMate\Repositories] "VaelShell"="$PackageFolder$\Grammars"` so Visual Studio loads the bundled grammar automatically. |
| VSIX manifest | `src/VaelShell.VS/source.extension.vsixmanifest` | Identity `Vaelworks.VaelShell`, display name `VaelShell (vsh)`, targeting Visual Studio `[17.0,19.0)` on amd64 and arm64. |

Keep the two grammar copies in sync with `vaelworks/vaelshell`
`editors/vscode/` whenever the grammar changes there — this repo intentionally
maintains no separate grammar.

## Requirements

- Visual Studio 2022 (17.x) or 2026 (18.x) on Windows, amd64 or arm64.
- `vsh` on your `PATH` for LSP features (diagnostics/completions/hover/symbols).
  If `vsh` lives elsewhere, set the `VSH_LSP_PATH` environment variable to its
  full path before launching Visual Studio; the language client spawns
  `%VSH_LSP_PATH% lsp` instead of `vsh lsp`. Highlighting works either way.

## Install the VSIX (TextMate + `vsh lsp`)

1. Get a `.vsix`:
   - **From CI:** open the latest successful *CI* run's `VaelShell-VSIX`
     artifact (`.github/workflows/ci.yml`, `windows-latest`), or
   - **Build it yourself** (see [Build](#build)).
2. Double-click the `.vsix` (or run `VaelShell.VS.vsix` from a terminal) and
   confirm installation into your Visual Studio instance.
3. Restart Visual Studio, open any `.vsh` / `.vash` / `.vshm` file (or a file whose first
   line is `#!/usr/bin/env vsh`), and confirm highlighting plus, with `vsh`
   available, LSP squiggles/completions/hover.

To remove it later: **Extensions → Manage Extensions → Installed → VaelShell
(vsh) → Uninstall**, then restart Visual Studio.

## Build

Requires Visual Studio 2022/2026 with the **Visual Studio extension
development** workload (provides MSBuild + the VSSDK targets), or just
MSBuild from a VS install on a Windows machine. The project is SDK-style,
targets `net472`, and uses `Microsoft.VSSDK.BuildTools` 17.x +
`Microsoft.VisualStudio.SDK` 17.x from NuGet.

From a **Developer Command Prompt** (or any shell with `msbuild` on `PATH`):

```bat
msbuild VaelShell.VS.sln /t:Restore /p:Configuration=Release
msbuild VaelShell.VS.sln /p:Configuration=Release
```

The VSIX lands under `src\VaelShell.VS\bin\Release\` (`*.vsix`, git-ignored).
GitHub Actions (`.github/workflows/ci.yml`, `windows-latest`) runs exactly
these two commands and uploads the `.vsix` as the `VaelShell-VSIX` artifact.

In Visual Studio: open `VaelShell.VS.sln`, build **Release**, then install
the `.vsix` from `src\VaelShell.VS\bin\Release\` (or press `Ctrl+F5` to deploy
to an experimental instance in Debug).

## Zero-build fallback: TextMate highlighting only

No VSIX handy? Visual Studio's native TextMate support can load the shared
VS Code bundle directly. Copy `editors/vscode/` from a checkout of
[`vaelworks/vaelshell`](https://github.com/vaelworks/vaelshell) into
`%USERPROFILE%\.vs\Extensions\vaelshell\`, then restart Visual Studio:

### PowerShell

```powershell
$dest = "$env:USERPROFILE\.vs\Extensions\vaelshell"
New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item -Recurse -Force .\editors\vscode\* $dest
```

### cmd

```bat
mkdir %USERPROFILE%\.vs\Extensions\vaelshell 2>nul
xcopy /E /Y /I editors\vscode\* %USERPROFILE%\.vs\Extensions\vaelshell\
```

### vsh

From inside `vsh` (REPL or a script), once `std/fs` is imported
(`cp-all` recursively copies a directory tree):

```vsh
import std/fs
cp-all("editors/vscode", "$host.HOME/.vs/Extensions/vaelshell")
```

> This fallback gives highlighting only — no `vsh lsp` diagnostics,
> completions, hover, or symbols. Install the VSIX above for the full
> experience. Update by re-running the copy (it overwrites), then restart
> Visual Studio. Remove by deleting `%USERPROFILE%\.vs\Extensions\vaelshell\`
> and restarting.

## Troubleshooting

- **No highlighting after VSIX install:** restart Visual Studio (extensions
  and TextMate repositories load at startup); confirm the `.vsh`/`.vash`/`.vshm` file
  opened is recognised (`vaelshell` status-bar language).
- **`vsh lsp` fails to start:** the client shows a notification on initialise
  failure. Put `vsh` on `PATH` (e.g. `blood build vaelshell.cli.main -o .\vsh.exe`
  in the main repo, then add that folder to `PATH`), or set `%VSH_LSP_PATH%`
  to the full `vsh.exe` path and restart Visual Studio. Details land in
  **View → Output → General** / the language-server output.
- **Stale grammar after updating the main repo:** rebuild/reinstall the VSIX,
  or re-run the zero-build copy above, then restart Visual Studio.

## License

MIT — see [LICENSE.md](LICENSE.md).
