namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData, List<string> history) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		int limit;
		if (CommandData.Args.Length == 0)
		{
			limit = history.Count;
		}
		else if (CommandData.Args.Length > 1 || !int.TryParse(CommandData.Args[0], out limit) || limit < 0 || limit > history.Count)
		{
			throw new ArgumentException($"Invalid arguments: [{string.Join(", ", CommandData.Args)}]");
		}

		int start = history.Count - limit;
		for (int i = start; i < history.Count; i++)
		{
			var command = history[i];
			CommandData.Writer.WriteLine($"    {i + 1}  {command}");
		}

		return true;
	}
}
