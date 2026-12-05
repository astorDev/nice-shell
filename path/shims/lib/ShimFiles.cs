using Copaster;
using File = Copaster.File;

namespace NiceShell;

public static class ShimFiles
{
    private static readonly UnixFileMode ShimMode =
        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
        UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
        UnixFileMode.OtherRead | UnixFileMode.OtherExecute;

    public static File SaveShFile(this Folder folder, string alias, string executablePath)
    {
        var file = folder.ShimFile(alias).UseContent(ShShimScript.Render(executablePath)).Save();
        if (!OperatingSystem.IsWindows())
        {
            System.IO.File.SetUnixFileMode(file.Path, ShimMode);
        }

        return file;
    }

    public static File SaveCmdFile(this Folder folder, string alias, string executablePath) =>
        folder.ShimFile($"{alias}.cmd").UseContent(CmdShimScript.Render(executablePath)).Save();

    public static File ShimFile(this Folder folder, string fileName) =>
        new(System.IO.Path.Combine(folder.FullPath, fileName));
}
