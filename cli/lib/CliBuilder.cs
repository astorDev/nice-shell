namespace NiceShell;

public class CliBuilder
{
    public IServiceCollection Services { get; } = new ServiceCollection();

    public ILoggingBuilder Logging { get; }

    public void AddCommand<TCommand>(string? nameOverride = null) where TCommand : Command
    {
        Services.AddCommand<TCommand>(nameOverride);
    }

    public void AddAsRootCommand<TCommand>(string? descriptionOverwrite = null) where TCommand : Command
    {
        Services.AddAsRootCommand<TCommand>(descriptionOverwrite);
    }

    public CliBuilder()
    {
        Services.AddLogging(l =>
        {
            l.SetMinimumLevel(LogLevel.Trace);
        });
        
        Logging = new LoggingBuilder(Services);
    }

    /// <summary>
    /// Builds the CLI application with the registered commands and services. 
    /// If no root command is pre-registered, a new root command will be created using the provided description.
    /// </summary>
    /// <param name="rootCommandDescription">Description of the root command. Required and used if no root command is pre-registered.</param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public Cli Build(string? rootCommandDescription = null, string[]? args = null)
    {
        var services = Services.BuildServiceProvider();
        var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Cli>>();

        try
        {
            return BuildCli(scope, logger, rootCommandDescription, args);
        }
        catch (Exception ex)
        {
            return new Cli(scope, logger, BuildResult.Exception(ex));
        }
    }

    private Cli BuildCli(IServiceScope scope, ILogger<Cli> logger, string? rootCommandDescription, string[]? args)
    {
        var preregisteredRootCommand = scope.ServiceProvider.GetService<RootCommand>();
        if (preregisteredRootCommand != null) return new Cli(scope, logger, BuildResult.RootCommandReady(preregisteredRootCommand));

        if (rootCommandDescription == null) throw new InvalidOperationException("Root command description is required when no root command is pre-registered.");

        if (args != null)
        {
            var gateResolutionStrategy = new CliGateRootCommandResolutionStrategy(scope, logger, rootCommandDescription, args);
            var cliFromGate = gateResolutionStrategy.Apply();
            if (cliFromGate != null) return cliFromGate;
        }

        var allCommands = scope.ServiceProvider.GetServices<Command>();

        var rootCommand = new RootCommand(rootCommandDescription);
        foreach (var command in allCommands) rootCommand.Subcommands.Add(command);

        return new Cli(scope, logger, BuildResult.RootCommandReady(rootCommand));
    }

    class LoggingBuilder(IServiceCollection services) : ILoggingBuilder
    {
        public IServiceCollection Services { get; } = services;
    }
}