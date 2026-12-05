namespace NiceShell;

public class GenerateCommand : Command
{
    public Option<string> folderOption = new("--folder", "-f") { Description = "Target folder.", DefaultValueFactory = _ => "." };
    public Argument<string> aliasArgument = new("alias") { Description = "Shim name.", Arity = ArgumentArity.ExactlyOne };
    public Argument<string> executableArgument = new("executable") { Description = "Executable to shim.", Arity = ArgumentArity.ExactlyOne };
    public ShimService shimService;

    public GenerateCommand(ShimService shimService) : base("generate", "Generate shims for an executable.")
    {
        this.shimService = shimService;
        Add(folderOption);
        Add(aliasArgument);
        Add(executableArgument);
        SetAction(Execute);
    }

    public void Execute(ParseResult parseResult)
    {
        var folder = new Copaster.Folder(Path.GetFullPath(parseResult.GetRequiredValue(folderOption)));
        var executable = new Copaster.File(Path.GetFullPath(parseResult.GetRequiredValue(executableArgument)));
        shimService.SaveFiles(folder, executable, parseResult.GetRequiredValue(aliasArgument));
    }
}
