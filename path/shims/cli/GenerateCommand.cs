namespace NiceShell;

public class GenerateCommand : Command
{
    private readonly Option<string> folderOption = new("--folder")
    {
        Description = "The folder in which to create the shim. Defaults to the current directory.",
        Required = false
    };

    private readonly Argument<string> nameArgument = new("name")
    {
        Description = "The name of the shim.",
        Arity = ArgumentArity.ExactlyOne
    };

    private readonly Argument<string> executableArgument = new("executable")
    {
        Description = "The executable to invoke.",
        Arity = ArgumentArity.ExactlyOne
    };

    public GenerateCommand() : base("generate", "Generate a command shim.")
    {
        Add(folderOption);
        Add(nameArgument);
        Add(executableArgument);
        SetAction(Execute);
    }

    public void Execute(ParseResult parseResult)
    {
        var name = parseResult.GetRequiredValue(nameArgument);
        var executable = parseResult.GetRequiredValue(executableArgument);
        var generator = CreateGenerator(parseResult);
        generator.Generate(name, executable);
    }

    public ShimGenerator CreateGenerator(ParseResult parseResult)
    {
        var folderPath = parseResult.GetValue(folderOption) ?? ".";
        var folder = new Copaster.Folder(folderPath);
        return ShimGenerator.ForCurrentOs(folder);
    }
}
