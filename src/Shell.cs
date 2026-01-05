using codecraftersshell.src.Commands;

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
		var split = SplitCommand(commandAndArgs);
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

	public static string[] SplitCommand(string command)
	{
		var res = new List<string>();
		var cur = new List<char>();
		char? quoteChar = null;
		bool escape = false;
		for (int i = 0; i < command.Length; i++)
		{
			if (escape)
			{
				cur.Add(command[i]);
				escape = false;
				continue;
			}

			if (quoteChar != null)
			{
				if (command[i] == quoteChar)
				{
					quoteChar = null;
				}
				else
				{
					cur.Add(command[i]);
				}

				continue;
			}

			if (command[i] is '\'' or '\"')
			{
				quoteChar = command[i];
				continue;
			}

			if (command[i] == '\\')
			{
				escape = true;
				continue;
			}

			if (char.IsWhiteSpace(command[i]))
			{
				if (cur.Count > 0)
				{
					res.Add(new string([.. cur]));
					cur.Clear();
				}

				continue;
			}

			cur.Add(command[i]);
		}

		if (cur.Count > 0)
		{
			res.Add(new string([.. cur]));
			cur.Clear();
		}

		return [.. res];
	}
}
