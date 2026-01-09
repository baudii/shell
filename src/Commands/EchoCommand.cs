using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class EchoCommand(CommandData commandData) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		CommandData.Writer.WriteLine(string.Join(' ', CommandData.Args));
		return true;
	}
}
