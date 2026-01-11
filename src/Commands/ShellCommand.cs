namespace codecraftersshell.src.Commands;

public abstract class ShellCommand(CommandData commandData)
{
	public CommandData CommandData => commandData;

	protected abstract bool ExecuteCommand();

	public bool Execute()
	{
		var result = ExecuteCommand();
		CommandData.Writer.Complete();
		return result;
	}
}
