using System.CommandLine;

namespace NiceShell.Logger.Playground;

[TestClass]
public class HelloTests
{
    [TestMethod]
    public void Message()
    {
        var command = new RootCommand("example hello test command");

        command.AddLoggingCliOptions();

        command.Parse(["--help"]).Invoke();
    }
}