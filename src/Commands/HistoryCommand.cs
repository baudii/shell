namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData, List<string> history) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		foreach (var command in history)
		{
			CommandData.Writer.WriteLine(command);
		}

		return true;
	}
}
