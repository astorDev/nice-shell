# NiceShell Shims

Cross-platform tool for generiting shims.

- Creates [sh shim](#sh-shim) on unix-systems.
- Creates both [.cmd](#cmd-shim) and sh shims on window.

## CLI

```sh
nice-shell-shims generate --folder target/folder alias path/to/executable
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

```

- one
- two

## CMD Shim

```sh

```

- one
- two