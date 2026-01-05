using codecraftersshell.src.Commands;
using codecraftersshell.src.InputParser;
using codecraftersshell.src.Output;

namespace codecraftersshell.src;

public class Shell
{
	private readonly Dictionary<string, Func<string[], ShellCommand>> _commandFactory;

	private readonly IPathEnvResolver _pathEnvResolver;
	private readonly IWorkingDirectoryController _workingDirectoryController;
	private readonly Func<IOutputWriter> _outputWriterFactory;

	public Shell(
		IPathEnvResolver pathEnvResolver,
		IWorkingDirectoryController workingDirectoryController,
		Func<IOutputWriter> outputWriterFactory)
	{
		_outputWriterFactory = outputWriterFactory;
		_pathEnvResolver = pathEnvResolver;
		_workingDirectoryController = workingDirectoryController;
		_commandFactory = new()
		{
			{ "echo", (args) => new EchoCommand(_outputWriterFactory(), args) },
			{ "type", (args) => new TypeCommand(_outputWriterFactory(), this, pathEnvResolver, args) },
			{ "exit", (args) => new ExitCommand(_outputWriterFactory(), args) },
			{ "pwd",  (args) => new PwdCommand(_outputWriterFactory(), _workingDirectoryController, args) },
			{ "cd",  (args) => new CdCommand(_outputWriterFactory(), _workingDirectoryController, args) },
		};
	}

	public void Run()
	{
		while (true)
		{
			// Console.Write(Environment.CurrentDirectory);
			Console.Write("$ ");
			var input = Console.ReadLine();
			if (string.IsNullOrWhiteSpace(input))
			{
				continue;
			}

			var shellCommand = ParseCommand(input);
			if (!shellCommand.Execute())
			{
				break;
			}
		}
	}

	public bool IsCommandBuiltIn(string command)
	{
		return _commandFactory.ContainsKey(command);
	}

	private ShellCommand ParseCommand(string input)
	{
		var commandData = CommandData.CreateFromRawInput(input);

		if (_commandFactory.TryGetValue(commandData.Command, out var shellCommandFactory))
		{
			return shellCommandFactory.Invoke(commandData.Args);
		}

		var executablePath = _pathEnvResolver.ResolveCommand(commandData.Command);
		if (!string.IsNullOrWhiteSpace(executablePath))
		{
			return new PathBinaryCommand(_outputWriterFactory(), _workingDirectoryController, commandData.Command, executablePath, commandData.Args);
		}

		return new CommandNotFound(_outputWriterFactory(), commandData.Command, commandData.Args);
	}
}
