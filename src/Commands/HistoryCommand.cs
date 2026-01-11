namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData, List<string> history) : ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		int limit = int.MaxValue;
		if (CommandData.Args.Length > 0)
		{
			limit = int.Parse(CommandData.Args[0]);
		}

		int n = 1;
		foreach (var command in history)
		{
			CommandData.Writer.WriteLine($"    {n++}  {command}");
			if (n > limit)
			{
				break;
			}
		}

		return true;
	}
}
