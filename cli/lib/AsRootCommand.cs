namespace NiceShell;


public static class CommandAsRoot
{
    extension (IServiceCollection services)
    {
        public IServiceCollection AddAsRootCommand<TCommand>(string? descriptionOverwrite = null) where TCommand : Command
        {
            services.AddSingleton<TCommand>();
            services.AddSingleton<RootCommand>(sp =>
            {
                var command = sp.GetRequiredService<TCommand>();
                var description = descriptionOverwrite ?? command.Description ?? throw new InvalidOperationException($"Command {typeof(TCommand).Name} has no description and no description override was provided.");

                return new RootingProxy(command, description);
            });

            return services;
        }
    }

    internal sealed class RootingProxy : RootCommand
    {
        public RootingProxy(Command wrapped, string description) : base(description)
        {
            foreach (var subcommand in wrapped.Subcommands) Subcommands.Add(subcommand);
            foreach (var option in wrapped.Options) Options.Add(option);
            foreach (var argument in wrapped.Arguments) Arguments.Add(argument);
            foreach (var alias in wrapped.Aliases) Aliases.Add(alias);

            Action = wrapped.Action;
            Hidden = wrapped.Hidden;
            TreatUnmatchedTokensAsErrors = wrapped.TreatUnmatchedTokensAsErrors;
        }
    }
}