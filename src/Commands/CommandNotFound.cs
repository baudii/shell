using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class CommandNotFound(
	IOutputWriter outputWriter, string command, string[] args) : ShellCommand(outputWriter, command, args)
{
	protected override bool ExecuteCommand()
	{
		OutputWriter.WriteLine($"{Command}: command not found", OutputType.Error);
		return true;
	}
}
