using System.Text;
using Confi;

namespace Playground;

[TestClass]
public class AutoRootTests
{
    [TestMethod]
    public async Task Hello()
    {
        await RunTest(["--verbose", "hello"], "Hello");
    }

    [TestMethod]
    public async Task Bye()
    {
        await RunTest(["--log-level=Debug", "bye"], "Bye");
    }

    [TestMethod]
    public async Task Help()
    {
        await RunTest(["--help"], null);
    }

    private async Task RunTest(string[] args, string? expected)
    {
        var sb = new StringBuilder();
        var app = TestAutoRootApp.Create(sb, args);
        await app.RunAutoRootCommand(args);
        if (expected is not null)
        {
            sb.ToString().ShouldBe(expected);
        }
    }
}

public class TestAutoRootApp
{
    public static Hesive.App Create(StringBuilder sb, string[] args)
    {
        var app = new Hesive.AppBuilder();

        app.Configuration.AddLoggingCliOptions(args);
        app.Logging.AddNiceShell();

        app.Services.AddSingleton(sb);
        app.Services.AddCommand<TestHelloCommand>();
        app.Services.AddCommand<TestByeCommand>();
        app.Services.AddAutoRootCommand("Test auto root command", configure: r =>
        {
            r.AddLoggingCliOptions();
        });

        return app.Build();
    }
}

public class TestHelloCommand : Command
{
    public TestHelloCommand(StringBuilder sb, ILogger<TestHelloCommand> logger) : base("hello", "Test hello command")
    {
        this.SetAction((pr) =>
        {
            logger.LogTrace("Starting Hello command");

            logger.LogDebug("Appending Hello to StringBuilder");
            sb.Append("Hello");
            logger.LogInformation("Added Hello to StringBuilder");
        });
    }
}

public class TestByeCommand : Command
{
    public TestByeCommand(StringBuilder sb, ILogger<TestByeCommand> logger) : base("bye", "Test bye command")
    {
        this.SetAction((pr) =>
        {
            logger.LogTrace("Starting Bye command");

            logger.LogDebug("Appending Bye to StringBuilder");
            sb.Append("Bye");
            logger.LogInformation("Added Bye to StringBuilder");
        });
    }
}