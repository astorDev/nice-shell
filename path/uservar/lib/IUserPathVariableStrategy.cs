namespace NiceShell;

public interface IUserPathVariableStrategy
{
    public void Ensure(string path);
    public void Remove(string path);
}
