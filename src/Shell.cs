using codecraftersshell.src.Commands;
using codecraftersshell.src.inputparser;

namespace codecraftersshell.src;

public class Shell
{
	private readonly IPathEnvResolver _pathEnvResolver;
	private readonly Dictionary<string, ShellCommand> _commands;

	private readonly TextWriter _writer;

	public Shell(TextWriter writer, IPathEnvResolver pathEnvResolver)
	{
		_commands = new()
		{
			{ "echo", new EchoCommand(this) },
			{ "type", new TypeCommand(this, pathEnvResolver) },
			{ "exit", new ExitCommand(this) },
			{ "pwd",  new PwdCommand(this) },
			{ "cd",  new CdCommand(this) },
		};

		_writer = writer;
		_pathEnvResolver = pathEnvResolver;
	}

	public bool IsCommandBuiltIn(string command)
	{
		return _commands.ContainsKey(command);
	}

	public bool ProcessCommand(string? command)
	{
		if (string.IsNullOrWhiteSpace(command))
		{
			return true;
		}

		var shellCommand = ParseCommand(command);
		return shellCommand.Execute();
	}

	public void Print(string str)
	{
		_writer.WriteLine(str);
	}

	private ShellCommand ParseCommand(string commandAndArgs)
	{
		var split = InputParser.SplitShellInput(commandAndArgs);
		var command = split[0];
		var args = split[1..];

		if (_commands.TryGetValue(command, out var shellCommand))
		{
			shellCommand.Args = args;
			return shellCommand;
		}

		var executablePath = _pathEnvResolver.ResolveCommand(command);
		if (!string.IsNullOrWhiteSpace(executablePath))
		{
			return new PathBinaryCommand(this, command, executablePath)
			{
				Args = args
			};
		}

		return new CommandNotFound(this, command);
	}
}
