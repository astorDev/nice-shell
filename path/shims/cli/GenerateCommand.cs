using Copaster;
using File = Copaster.File;

namespace NiceShell;

public class GenerateCommand : Command
{
    private readonly Option<string> folderOption = new("--folder", "-f")
    {
        Description = "The folder to write the shims to.",
        DefaultValueFactory = _ => "."
    };

    private readonly Argument<string> aliasArgument = new("alias")
    {
        Description = "The name of the shim.",
        Arity = ArgumentArity.ExactlyOne
    };

    private readonly Argument<string> pathArgument = new("path")
    {
        Description = "The path to the executable to shim.",
        Arity = ArgumentArity.ExactlyOne
    };

    private readonly ShimService shimService;

    public GenerateCommand(ShimService shimService) : base("generate", "Generate shims for an executable.")
    {
        Add(folderOption);
        Add(aliasArgument);
        Add(pathArgument);
        SetAction(Execute);

        this.shimService = shimService;
    }

    public void Execute(ParseResult parseResult)
    {
        var folder = new Folder(parseResult.GetRequiredValue(folderOption));
        var executable = new File(parseResult.GetRequiredValue(pathArgument));
        var alias = parseResult.GetRequiredValue(aliasArgument);
        shimService.SaveFiles(folder, executable, alias);
    }
}
