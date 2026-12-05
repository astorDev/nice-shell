namespace NiceShell;

public static class CmdShim
{
    public const char UnsafeCharacter = '%';

    public const string Template = """
@echo off
call "{0}" %*
exit /b %ERRORLEVEL%

""";

    public const string Extension = ".cmd";

    public static readonly ShimSaver Saver = new(SaveTo, "cmd");

    public static string Content(File executableFile)
    {
        var absolutePath = Path.GetFullPath(executableFile.FullPath);
        if (absolutePath.Contains(UnsafeCharacter)) throw new ArgumentException("Executable path contains '%' which cannot be safely represented in a command shim.", nameof(executableFile));
        var script = string.Format(Template, absolutePath);
        return script.ReplaceLineEndings("\r\n");
    }

    public static FileSave SaveTo(Folder folder, string alias, File executableFile)
    {
        var content = Content(executableFile);
        var shimFileTarget = folder.File(alias + Extension);
        return shimFileTarget.SaveContent(content);
    }
}