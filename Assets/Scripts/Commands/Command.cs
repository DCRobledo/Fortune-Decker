public abstract class Command
{
    public abstract void Execute();

    public abstract void ExecuteWithParameters(params object[] parameters);

    public abstract void Undo();
}