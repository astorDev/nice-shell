namespace NiceShell;

public static class CopasterFileExtensions
{
    public static Copaster.File EnsureExists(this Copaster.File file)
    {
        if (file.Exists) return file;
        EnsureParentExists(file);
        CreateFile(file);
        return file;
    }

    public static void EnsureParentExists(Copaster.File file)
    {
        var directoryPath = System.IO.Path.GetDirectoryName(file.FullPath);
        if (directoryPath is null) throw new InvalidOperationException($"Could not resolve the parent directory for `{file.Path}`.");
        var folder = new Copaster.Folder(directoryPath);
        folder.EnsureExists();
    }

    public static void CreateFile(Copaster.File file)
    {
        using var stream = System.IO.File.Open(file.Path, FileMode.OpenOrCreate);
    }
}
