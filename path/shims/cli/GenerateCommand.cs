namespace NiceShell;

public class GenerateCommand : Command
{
    public const string DefaultFolder = ".";

    private readonly ShimService shimService;

    public Option<string> FolderOption = new("--folder", "-f")
    {
        Description = "The folder to write shims into.",
        DefaultValueFactory = _ => DefaultFolder
    };

    public Argument<string> AliasArgument = new("alias")
    {
        Description = "The shim alias.",
        Arity = ArgumentArity.ExactlyOne
    };

    public Argument<string> ExecutableArgument = new("executable")
    {
        Description = "The executable path to shim.",
        Arity = ArgumentArity.ExactlyOne
    };

    public GenerateCommand(ShimService shimService) : base("generate", "Generate executable shims.")
    {
        this.shimService = shimService;
        Add(FolderOption);
        Add(AliasArgument);
        Add(ExecutableArgument);
        SetAction(Execute);
    }

    public void Execute(ParseResult result)
    {
        var folder = new Copaster.Folder(result.GetValue(FolderOption) ?? ".");
        var alias = result.GetRequiredValue(AliasArgument);
        var executable = new Copaster.File(result.GetRequiredValue(ExecutableArgument));
        shimService.SaveFiles(folder, executable, alias);
    }
}
