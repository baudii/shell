namespace codecraftersshell.src.Commands;

public abstract class ShellCommand(TextWriter outputWriter, string command, string[] args)
{
	protected TextWriter OutputWriter => outputWriter;
	public string Command => command;
	public string[] Args => args;

	protected abstract bool ExecuteCommand();

	public bool Execute()
	{
		return ExecuteCommand();
	}
}
