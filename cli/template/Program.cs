var builder = new Hesive.AppBuilder();

builder.Configuration.AddLoggingCliOptions(args);
builder.Logging.AddNiceShell();

builder.Services.AddCommand<GreetCommand>();
builder.Services.AddAutoRootCommand("ProjectName ModuleName", configure: r =>
{
    r.AddLoggingCliOptions();
});

var app = builder.Build();
return await app.RunAutoRootCommand(args);