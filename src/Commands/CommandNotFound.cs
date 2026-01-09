using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class CommandNotFound(CommandData commandData) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		CommandData.Writer.WriteLine($"{CommandData.Command}: command not found", OutputType.Error);
		return true;
	}
}
