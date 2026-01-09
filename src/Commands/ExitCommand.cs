using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class ExitCommand(CommandData commandData) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		return false;
	}
}
