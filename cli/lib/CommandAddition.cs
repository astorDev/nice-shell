namespace NiceShell;

public static class CommandAddition
{
    extension (IServiceCollection services)
    {
        public IServiceCollection AddCommand<TCommand>(string? nameOverride = null) where TCommand : Command
        {
            services.AddScoped<TCommand>();

            if (nameOverride == null)
            {
                services.AddScoped<Command, TCommand>();
            }
            else
            {
                services.AddScoped<Command>(sp =>
                {
                    var command = sp.GetRequiredService<TCommand>();
                    return new RenameProxy(command, nameOverride);
                });
            }

            return services;
        }
    }

    internal sealed class RenameProxy : Command
    {
        public RenameProxy(Command wrapped, string overrideName) : base(overrideName, wrapped.Description)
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