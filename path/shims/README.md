# NiceShell Shims

Cross-platform tool for generiting shims.

- Creates bash shim on unix-systems.
- Creates both .cmd and bash shims on window.

## CLI

How to use cli:

```sh
nice-shell-shims generate --folder target/folder alias path/to/executable
```

## Lib

How to use lib:

```csharp
var generator = ShimGenerator.ForCurrentOS(loggerFactory);
IReadOnlyList<Copaster.File> shimFiles = generator.CreateOrUpdateFiles(
    targetFolder, // Copaster.Folder
    executableFile, // Copaster.File
    alias,
);
```

