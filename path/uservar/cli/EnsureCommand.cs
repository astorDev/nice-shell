namespace NiceShell;

public class EnsureCommand : Command
{
    private readonly IUserPathVariableStrategy userPathVariable;

    public Argument<string> pathArgument = new("path")
    {
        Description = "The path to add to the user PATH.",
        Arity = ArgumentArity.ExactlyOne
    };

    public EnsureCommand(IUserPathVariableStrategy userPathVariable)
        : base("ensure", "Ensure a path is present in the user PATH.")
    {
        this.userPathVariable = userPathVariable;
        Add(pathArgument);
        SetAction(Execute);
    }

    public void Execute(ParseResult parseResult)
    {
        var path = parseResult.GetRequiredValue(pathArgument);
        userPathVariable.Ensure(path);
    }
}
