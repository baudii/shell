using codecraftersshell.src.Commands;

namespace codecraftersshell.src;

public static class Shell
{
	public static readonly Dictionary<string, ShellCommand> Commands = new()
	{
		{ "echo", new EchoCommand() },
		{ "type", new TypeCommand() },
		{ "exit", new ExitCommand() },
	};

	public static bool ProcessCommand(string? command)
	{
		if (string.IsNullOrWhiteSpace(command))
		{
			return true;
		}

		var shellCommand = ParseCommand(command);
		return shellCommand.Execute();
	}

	private static ShellCommand ParseCommand(string commandAndArgs)
	{
		var split = commandAndArgs.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		var command = split[0];
		var args = split[1..];

		if (Commands.TryGetValue(command, out var shellCommand))
		{
			shellCommand.Args = args;
			return shellCommand;
		}

		return new CommandNotFound(command);
	}
}
