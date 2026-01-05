using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class CommandNotFound(
	IOutputWriter outputWriter, string command, string[] args) : ShellCommand(outputWriter, command, args)
{
	protected override bool ExecuteCommand()
	{
		OutputWriter.WriteError($"{Command}: command not found");
		return true;
	}
}
