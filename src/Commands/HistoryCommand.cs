namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		CommandData.Writer.WriteLine(string.Join(' ', CommandData.Args));
		return true;
	}
}
