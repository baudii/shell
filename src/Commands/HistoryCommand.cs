namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData, List<string> history) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		int n = 1;
		foreach (var command in history)
		{
			CommandData.Writer.WriteLine($"    {n}  {command}");
			n++;
		}

		return true;
	}
}
