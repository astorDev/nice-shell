# NiceShell Shims

Cross-platform tool for generiting shims.

- Creates [sh shim](#sh-shim) on unix-systems.
- Creates both [.cmd](#cmd-shim) and sh shims on window.

## CLI

```sh
nice-shell-shims generate --folder target/folder alias path/to/executable

Created sh shim `absolute/path/to/shim`
Updated cmd shim `absolute/path/to/shim.cmd`
```

- `--folder -f` is optional. Defaults to `.`

## Lib

```csharp
services.AddShimServiceForCurrentOs();
```

```csharp
class ShimService
{
    IReadOnlyList<Copaster.File> SaveFiles(
        Copaster.Folder targetFolder,
        Copaster.File executableFileToShim,
        string alias
    );
}
```

## SH Shim

```sh
#!/bin/sh
exec "/abs/path/to/executable" "$@"
```

- Shebang: `#!/bin/sh`
- Executable path is written as an absolute path in double quotes
- Paths containing shell-special characters (e.g. `$`, `` ` ``, `\`, `"`, `'`, newlines) are rejected at generation time
- On Windows the path uses the mixed form `C:/...` with forward slashes only
- Arguments are forwarded with `"$@"`, and `exec` passes the exit code through
- Line endings are LF (`.ReplaceLineEndings("\n")`). CRLF breaks the `#!/bin/sh` shebang
- File mode is `0755` (`rwxr-xr-x`): the owner can edit it, and every user can run it from a shared PATH folder

```csharp
static readonly UnixFileMode ShimMode =
    UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
    UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
    UnixFileMode.OtherRead | UnixFileMode.OtherExecute;

if (!OperatingSystem.IsWindows())
{
    File.SetUnixFileMode(shimPath, ShimMode);
}
```

## CMD Shim

```bat
@echo off
call "C:\abs\path\executable.exe" %*
exit /b %ERRORLEVEL%
```

- Executable path is written as an absolute path in double quotes
- Paths containing `%` are rejected at generation time
- `call` is used for every target, so `.exe` and `.cmd`/`.bat` both work
- Arguments are forwarded with `%*`, and `exit /b %ERRORLEVEL%` keeps the exit code
- Known caveat: `call` re-expands `^` and `%` in arguments, so arguments containing them may be altered
- Line endings are CRLF (`.ReplaceLineEndings("\r\n")`), which `cmd.exe` expects for batch files

## Generation Behavior

- Alias must match `^[A-Za-z0-9_.-]+$`, otherwise generation throws
- Executable path is resolved to an absolute path before it is baked in
- If the executable does not exist, a warning is logged and the shim is written anyway
- Existing shim files are overwritten
- Windows writes `alias` (SH shim) and `alias.cmd` (CMD shim) side by side
- Errors are reported by throwing an exception
- The lib has no default folder. The CLI defaults `--folder` to `.`