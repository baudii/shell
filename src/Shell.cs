using codecraftersshell.src.AutoCompletion;
using codecraftersshell.src.Commands;
using codecraftersshell.src.InputParsers;
using codecraftersshell.src.Output;

namespace codecraftersshell.src;

public class Shell
{
	private readonly Dictionary<string, Func<IOutputWriter, string[], ShellCommand>> _commandFactory;

	private readonly IPathEnvResolver _pathEnvResolver;
	private readonly IWorkingDirectoryController _workingDirectoryController;
	private readonly Func<IRedirectableOutputWriter> _outputWriterFactory;

	private static HashSet<string> _specialCommands = [">", "1>", ">>", "1>>", "2>", "2>>", "|"];

	public Shell(
		IPathEnvResolver pathEnvResolver,
		IWorkingDirectoryController workingDirectoryController,
		Func<IRedirectableOutputWriter> outputWriterFactory)
	{
		_outputWriterFactory = outputWriterFactory;
		_pathEnvResolver = pathEnvResolver;
		_workingDirectoryController = workingDirectoryController;
		_commandFactory = new()
		{
			{ "echo", (outputWriter, args) => new EchoCommand(outputWriter, args) },
			{ "type", (outputWriter, args) => new TypeCommand(outputWriter, this, pathEnvResolver, args) },
			{ "exit", (outputWriter, args) => new ExitCommand(outputWriter, args) },
			{ "pwd",  (outputWriter, args) => new PwdCommand(outputWriter, _workingDirectoryController, args) },
			{ "cd",   (outputWriter, args) => new CdCommand(outputWriter, _workingDirectoryController, args) },
		};
	}

	public void Run()
	{
		var allExecutables = _pathEnvResolver.GetAllExecutables();
		string[] commands = [.. _commandFactory.Keys, .. allExecutables];
		ReadLine.AutoCompletionHandler = new AutoCompletionHandler(commands);
		ReadLine.HistoryEnabled = true;

		while (true)
		{
			// Console.Write(Environment.CurrentDirectory
			var input = ReadLine.Read(prompt: "$ ");
			if (string.IsNullOrWhiteSpace(input))
			{
				continue;
			}

			List<CommandData> commandDatas;
			try
			{
				commandDatas = ParseInput(input, () => ReadLine.Read(prompt: "> "));
			}
			catch (Exception ex)
			{
				var bashOutput = _outputWriterFactory.Invoke();
				bashOutput.WriteLine($"-bash: {ex.Message}", OutputType.Error);
				continue;
			}

			foreach (var commandData in commandDatas)
			{
				using var command = GetShellCommand(commandData);
				if (!command.Execute())
				{
					return;
				}
			}
		}
	}

	public bool IsCommandBuiltIn(string command)
	{
		return _commandFactory.ContainsKey(command);
	}

	private List<CommandData> ParseInput(string input, Func<string?> inputGetter)
	{
		var result = new List<CommandData>();
		var commandWords = InputParser.ParseRawInput(input);
		var start = 0;
		var end = GetCommandEnd(commandWords, start);
		StringWriter? pipeWriter = null;

		while (start < end)
		{
			var command = commandWords[start];
			var args = commandWords[(start + 1)..end].ToArray();
			var outputWriter = _outputWriterFactory.Invoke();
			var commandData = new CommandData(command, args, outputWriter, pipeWriter);
			pipeWriter = null;

			result.Add(commandData);

			if (end == commandWords.Count)
			{
				break;
			}

			if (end + 1 >= commandWords.Count)
			{
				do
				{
					input = inputGetter()!;
				}
				while (string.IsNullOrWhiteSpace(input));

				var nextCommandWords = InputParser.ParseRawInput(input);
				commandWords.AddRange(nextCommandWords);
			}

			HandleSpecialCommand(commandWords, outputWriter, ref end, ref pipeWriter);
			start = end + 1;
			end = GetCommandEnd(commandWords, start);
		}

		return result;
	}

	private static void HandleSpecialCommand(List<string> commandWords, IRedirectableOutputWriter outputWriter, ref int end, ref StringWriter? pipeWriter)
	{
		var specialCommand = commandWords[end];
		if (specialCommand is ">" or "1>" or ">>" or "1>>" or "2>" or "2>>")
		{
			var redirectType = specialCommand.EndsWith(">>", StringComparison.Ordinal) ? RedirectType.Append : RedirectType.Overwrite;
			var outputType = specialCommand.StartsWith('2') ? OutputType.Error : OutputType.Output;
			var destination = commandWords[++end];
			outputWriter.RedirectToFile(destination, outputType, redirectType);
		}
		else if (specialCommand is "|")
		{
			pipeWriter = new StringWriter();
			outputWriter.RedirectToWriter(pipeWriter);
		}
		else
		{
			throw new ArgumentException($"Special command {specialCommand} is not supported");
		}
	}

	private static int GetCommandEnd(List<string> commandWords, int start)
	{
		int end = commandWords.Count;
		for (int i = start; i < commandWords.Count; i++)
		{
			var word = commandWords[i];
			if (_specialCommands.Contains(word))
			{
				end = i;
				break;
			}
		}

		return end;
	}

	private ShellCommand GetShellCommand(CommandData commandData)
	{
		if (_commandFactory.TryGetValue(commandData.Command, out var shellCommandFactory))
		{
			return shellCommandFactory.Invoke(commandData.Writer, commandData.Args);
		}

		var executablePath = _pathEnvResolver.ResolveCommand(commandData.Command);
		if (!string.IsNullOrWhiteSpace(executablePath))
		{
			return new PathBinaryCommand(commandData.Writer, _workingDirectoryController, commandData, executablePath);
		}

		return new CommandNotFound(commandData.Writer, commandData.Command, commandData.Args);
	}
}
