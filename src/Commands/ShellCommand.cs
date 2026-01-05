using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public abstract class ShellCommand(IOutputWriter outputWriter, string command, string[] args)
{
	protected IOutputWriter OutputWriter => outputWriter;
	public string Command => command;
	public string[] Args => args;

	protected abstract bool ExecuteCommand();

	public bool Execute()
	{
		foreach (var arg in Args)
		{
			if (arg.EndsWith('>'))
			{

			}
		}

		return ExecuteCommand();
	}
}
