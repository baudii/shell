using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class ExitCommand(
	IOutputWriter outputWriter, string[] args) : ShellCommand(outputWriter, "exit", args)
{
	protected override bool ExecuteCommand()
	{
		return false;
	}
}
