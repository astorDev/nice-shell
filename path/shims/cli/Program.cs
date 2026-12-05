var builder = new Hesive.AppBuilder();

builder.Configuration.AddLoggingCliOptions(args);
builder.Logging.AddNiceShell();

builder.Services.AddShimServiceForCurrentOs();
builder.Services.AddCommand<GenerateCommand>();
builder.Services.AddAutoRootCommand("NiceShell Module", configure: r =>
{
    r.AddLoggingCliOptions();
});

var app = builder.Build();
return await app.RunAutoRootCommand(args);