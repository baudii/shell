using codecraftersshell.src.Commands;
using codecraftersshell.src.inputparser;

namespace codecraftersshell.src;

public class Shell
{
	private readonly IPathEnvResolver _pathEnvResolver;
	private readonly IWorkingDirectoryController _workingDirectoryController;
	private readonly Dictionary<string, Func<string[], ShellCommand>> _commandFactory;
	private readonly TextWriter _mainWriter;

	public Shell(
		TextWriter writer,
		IPathEnvResolver pathEnvResolver,
		IWorkingDirectoryController workingDirectoryController)
	{
		_mainWriter = writer;
		_pathEnvResolver = pathEnvResolver;
		_workingDirectoryController = workingDirectoryController;
		_commandFactory = new()
		{
			{ "echo", (args) => new EchoCommand(_mainWriter, args) },
			{ "type", (args) => new TypeCommand(_mainWriter, this, pathEnvResolver, args) },
			{ "exit", (args) => new ExitCommand(_mainWriter, args) },
			{ "pwd",  (args) => new PwdCommand(_mainWriter, _workingDirectoryController, args) },
			{ "cd",  (args) => new CdCommand(_mainWriter, _workingDirectoryController, args) },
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
			return new PathBinaryCommand(_mainWriter, _workingDirectoryController, commandData.Command, executablePath, commandData.Args);
		}

		return new CommandNotFound(_mainWriter, commandData.Command, commandData.Args);
	}
}
