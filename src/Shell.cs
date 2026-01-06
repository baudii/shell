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
		ReadLine.HistoryEnabled = true;
		ReadLine.AutoCompletionHandler = new AutoCompletionHandler([.. _commandFactory.Keys]);
		while (true)
		{
			// Console.Write(Environment.CurrentDirectory);
			var input = ReadLine.Read(prompt: "$ ");
			if (string.IsNullOrWhiteSpace(input))
			{
				continue;
			}

			var commandData = ParseCommand(input);
			using var command = GetShellCommand(commandData);
			if (!command.Execute())
			{
				break;
			}
		}
	}

	public bool IsCommandBuiltIn(string command)
	{
		return _commandFactory.ContainsKey(command);
	}

	private CommandData ParseCommand(string input)
	{
		var commandWords = InputParser.ParseRawInput(input);
		var outputWriter = _outputWriterFactory.Invoke();
		int i = 0;
		for (; i < commandWords.Length; i++)
		{
			var word = commandWords[i];
			if (word is ">" or "1>" or ">>" or "1>>")
			{
				var redirectType = word is ">>" or "1>>" ? RedirectType.Append : RedirectType.Overwrite;
				if (i + 1 < commandWords.Length)
				{
					var destination = commandWords[i + 1];
					outputWriter.RedirectToFile(destination, redirectType: redirectType);
				}

				break;
			}
			else if (word is "2>" or "2>>")
			{
				var redirectType = word is "2>>" ? RedirectType.Append : RedirectType.Overwrite;
				if (i + 1 < commandWords.Length)
				{
					var destination = commandWords[i + 1];
					outputWriter.RedirectToFile(destination, OutputType.Error, redirectType: redirectType);
				}

				break;
			}
		}

		return new CommandData(commandWords[0], commandWords[1..i], outputWriter);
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
			return new PathBinaryCommand(commandData.Writer, _workingDirectoryController, commandData.Command, executablePath, commandData.Args);
		}

		return new CommandNotFound(commandData.Writer, commandData.Command, commandData.Args);
	}
}
