using Microsoft.Extensions.Logging;

var builder = new Hesive.AppBuilder();

builder.Configuration.AddLoggingCliOptions(args);
builder.Logging.AddNiceShell();

builder.Services.AddSingleton<IUserPathVariableStrategy>(services =>
{
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();
    return UserPathVariableEditor.ForCurrentOS(loggerFactory);
});
builder.Services.AddCommand<EnsureCommand>();
builder.Services.AddCommand<RemoveCommand>();
builder.Services.AddAutoRootCommand("NiceShell Module", configure: r =>
{
    r.AddLoggingCliOptions();
});

var app = builder.Build();
return await app.RunAutoRootCommand(args);