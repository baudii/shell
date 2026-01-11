namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData, List<string> history) : ShellCommand(commandData)
{
	private static int LastIndex { get; set; } = 0;

	protected override bool ExecuteCommand()
	{
		int limit = -1;
		var args = CommandData.Args;
		if (args.Length > 0)
		{
			var handled = HandleLimit(args, ref limit);
			handled = handled || HandleFileHistory(args);

			if (!handled)
			{
				throw new ArgumentException($"Invalid arguments: {string.Join(", ", args)}");
			}
		}

		int start = limit < 0 ? 0 : history.Count - limit;
		for (int i = start; i < history.Count; i++)
		{
			var command = history[i];
			CommandData.Writer.WriteLine($"    {i + 1}  {command}");
		}

		return true;
	}

	private bool HandleLimit(string[] args, ref int limit)
	{
		var arg = args[0];
		if (!int.TryParse(arg, out var parsed))
		{
			return false;
		}

		if (parsed < 0 || parsed > history.Count)
		{
			throw new ArgumentException($"Invalid limit: {parsed}");
		}

		limit = parsed;
		return true;
	}

	private bool HandleFileHistory(string[] args)
	{
		var arg = args[0];
		if (arg is not ("-r" or "-w" or "-a"))
		{
			return false;
		}

		var file = args[1];
		switch (arg)
		{
			case "-r":
				if (!File.Exists(file))
				{
					throw new ArgumentException($"File not found: {file}");
				}

				var savedHistory = File.ReadAllLines(file);
				history.AddRange(savedHistory);
				break;
			case "-w":
				File.WriteAllLines(file, history);
				break;
			case "-a":
				File.AppendAllLines(file, history[LastIndex..]);
				LastIndex = history.Count;
				break;
		}

		return true;
	}
}
