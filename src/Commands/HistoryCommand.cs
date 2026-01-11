namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData, List<string> history) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		int limit = -1;
		if (CommandData.Args.Length > 0)
		{
			limit = int.Parse(CommandData.Args[0]);
		}

		int start = limit > 0 ? history.Count - limit : 0;
		for (int i = start; i < history.Count; i++)
		{
			var command = history[i];
			CommandData.Writer.WriteLine($"    {i + 1}  {command}");
		}

		return true;
	}
}
