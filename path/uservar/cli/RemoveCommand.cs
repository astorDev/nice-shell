namespace NiceShell;

public class RemoveCommand : Command
{
    private readonly IUserPathVariableStrategy userPathVariable;

    public Argument<string> folderArgument = new("folder")
    {
        Description = "The folder to remove from the user PATH.",
        Arity = ArgumentArity.ExactlyOne
    };

    public RemoveCommand(IUserPathVariableStrategy userPathVariable)
        : base("remove", "Remove a folder from the user PATH.")
    {
        this.userPathVariable = userPathVariable;
        Add(folderArgument);
        SetAction(Execute);
    }

    public void Execute(ParseResult parseResult)
    {
        var folder = parseResult.GetRequiredValue(folderArgument);
        userPathVariable.Remove(folder);
    }
}
