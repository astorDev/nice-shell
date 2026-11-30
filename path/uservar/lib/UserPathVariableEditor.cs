using Microsoft.Extensions.Logging;

namespace NiceShell;

public static class UserPathVariableEditor
{
    public static IUserPathVariableStrategy ForCurrentOS(ILoggerFactory loggerFactory) =>
        OperatingSystem.IsWindows()
            ? CreateWindowsEditor(loggerFactory)
            : CreateUnixEditor(loggerFactory);

    public static WindowsUserPathVariable CreateWindowsEditor(ILoggerFactory loggerFactory)
    {
        var logger = loggerFactory.CreateLogger<WindowsUserPathVariable>();
        return new WindowsUserPathVariable(logger);
    }

    public static UnixUserPathProfile CreateUnixEditor(ILoggerFactory loggerFactory)
    {
        var logger = loggerFactory.CreateLogger<UnixUserPathProfile>();
        return UnixUserPathProfile.ForCurrentShell(logger);
    }
}
