namespace codecraftersshell.src.Commands;

public class HistoryCommand(CommandData commandData, List<string> history) : ShellCommand(commandData)
{
	enum ArgsToHandle
	{
		Limit = 1,
		Read = 2,
		Write = 4,
		Append = 8,
	}

	private static int LastIndex = 0;

	protected override bool ExecuteCommand()
	{
		int flagsHandled = 0;
		int limit = -1;
		if (CommandData.Args.Length > 0)
		{
			var arg = CommandData.Args[0];
			if (int.TryParse(arg, out var parsed))
			{
				SetFlag(arg, ArgsToHandle.Limit, ref flagsHandled);
				if (parsed < 0 || parsed > history.Count)
				{
					throw new ArgumentException($"Invalid limit: {limit}");
				}

				limit = parsed;
			}
			else if (arg is "-r")
			{
				SetFlag(arg, ArgsToHandle.Read, ref flagsHandled);
				var file = CommandData.Args[1];
				if (!File.Exists(file))
				{
					throw new ArgumentException($"File not found: {file}");
				}

				var savedHistory = File.ReadAllLines(file);
				history.AddRange(savedHistory);
				return true;
			}
			else if (arg is "-w")
			{
				SetFlag(arg, ArgsToHandle.Write, ref flagsHandled);
				var file = CommandData.Args[1];
				using var fileStream = File.Open(file, FileMode.Create, FileAccess.Write);
				using var streamWriter = new StreamWriter(fileStream);
				foreach (var item in history)
				{
					streamWriter.WriteLine(item);
				}

				return true;
			}
			else if (arg is "-a")
			{
				SetFlag(arg, ArgsToHandle.Append, ref flagsHandled);
				var file = CommandData.Args[1];
				using var fileStream = File.Open(file, FileMode.Append, FileAccess.Write);
				using var streamWriter = new StreamWriter(fileStream);
				foreach (var item in history[LastIndex..])
				{
					streamWriter.WriteLine(item);
				}

				LastIndex = history.Count - 1;
				return true;
			}
			else
			{
				throw new ArgumentException($"Not supported: {arg}");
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

	private static void SetFlag(string arg, ArgsToHandle flag, ref int flagsHandled)
	{
		if ((flagsHandled & (int)flag) != 0)
		{
			throw new ArgumentException($"Invalid argument: {arg}");
		}

		flagsHandled |= (int)flag;
	}
}
