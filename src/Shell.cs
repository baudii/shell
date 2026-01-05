using codecraftersshell.src.Commands;
using codecraftersshell.src.inputparser;
using codecraftersshell.src.Output;

namespace codecraftersshell.src;

public class Shell
{
	private readonly Dictionary<string, Func<string[], ShellCommand>> _commandFactory;

	private readonly IPathEnvResolver _pathEnvResolver;
	private readonly IWorkingDirectoryController _workingDirectoryController;
	private readonly IOutputWriter _outputWriter;

	public Shell(
		IPathEnvResolver pathEnvResolver,
		IWorkingDirectoryController workingDirectoryController,
		IOutputWriter outputWriter)
	{
		_outputWriter = outputWriter;
		_pathEnvResolver = pathEnvResolver;
		_workingDirectoryController = workingDirectoryController;
		_commandFactory = new()
		{
			{ "echo", (args) => new EchoCommand(_outputWriter, args) },
			{ "type", (args) => new TypeCommand(_outputWriter, this, pathEnvResolver, args) },
			{ "exit", (args) => new ExitCommand(_outputWriter, args) },
			{ "pwd",  (args) => new PwdCommand(_outputWriter, _workingDirectoryController, args) },
			{ "cd",  (args) => new CdCommand(_outputWriter, _workingDirectoryController, args) },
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

		if (_commandFactory.TryGetValue(commandData.Command, out var shellCommand))
		{
			return shellCommand.Invoke(commandData.Args);
		}

		var executablePath = _pathEnvResolver.ResolveCommand(commandData.Command);
		if (!string.IsNullOrWhiteSpace(executablePath))
		{
			return new PathBinaryCommand(_outputWriter, _workingDirectoryController, commandData.Command, executablePath, commandData.Args);
		}

		return new CommandNotFound(_outputWriter, commandData.Command, commandData.Args);
	}
}
