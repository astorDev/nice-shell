namespace NiceShell;

public class AutoRootCommand : RootCommand
{
    public AutoRootCommand(IEnumerable<Command> commands, string description) 
        : base(description)
    {
        foreach (var command in commands)
        {
            Add(command);
        }
    }
}

public static class AutoRootCommandExtensions
{
    extension (IServiceCollection services)
    {
        public IServiceCollection AddAutoRootCommand(string description, Action<RootCommand>? configure = null)
        {
            return services.AddSingleton<RootCommand>(sp =>
            {
                var commands = sp.GetServices<Command>();

                var autoRootCommand = new AutoRootCommand(commands, description);
                configure?.Invoke(autoRootCommand);
                return autoRootCommand;
            });
        }

        public IServiceCollection AddCommand<TCommand>() where TCommand : Command
        {
            return services.AddSingleton<Command, TCommand>();
        }
    }

    extension (Hesive.App app)
    {
        public async Task<int> RunAutoRootCommand(string[] args)
        {
            var rootCommand = app.Services.GetRequiredService<RootCommand>();
            return await rootCommand.Parse(args).InvokeAsync();
        }
    }
}