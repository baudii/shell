using codecraftersshell.src.Commands;

namespace codecraftersshell.src;

public static class Shell
{
	public static string WorkingDirectory;

	public static readonly Dictionary<string, ShellCommand> Commands = new()
	{
		{ "echo", new EchoCommand() },
		{ "type", new TypeCommand() },
		{ "exit", new ExitCommand() },
		{ "pwd",  new PwdCommand() },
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

	public static string? FindBinaryInPath(string command)
	{
		var pathEnumerable = EnumeratePathEnv();
		foreach (var pathDir in pathEnumerable)
		{
			var attr = File.GetAttributes(pathDir);
			if ((attr & FileAttributes.Directory) != 0)
			{
				var binary = FindBinaryInDirectory(command, pathDir);
				if (!string.IsNullOrWhiteSpace(binary))
				{
					return binary;
				}
			}
		}
		
		return null;
	}

	private static string? FindBinaryInDirectory(string command, string directory)
	{
		string commandFile = Path.Combine(directory, command);
		if (OperatingSystem.IsWindows())
		{
			return ToWindowsExecutable(commandFile);
		}

		if (!File.Exists(commandFile))
		{
			return null;
		}

		var fileMode = File.GetUnixFileMode(commandFile);
		if ((fileMode & (UnixFileMode.OtherExecute | UnixFileMode.GroupExecute | UnixFileMode.UserExecute)) == 0)
		{
			return null;
		}

		return commandFile;
	}

	private static string? ToWindowsExecutable(string file)
	{
		var pathExtEnv = Environment.GetEnvironmentVariable("PATHEXT");
		if (string.IsNullOrWhiteSpace(pathExtEnv))
		{
			pathExtEnv = ".COM;.EXE;.BAT;.CMD";
		}

		var extensions = pathExtEnv
			.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Select(ext => ext.StartsWith('.') ? ext : '.' + ext)
			.Select(ext => ext.ToLower())
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToArray();

		if (Path.HasExtension(file))
		{
			var fileExtension = Path.GetExtension(file);
			if (!File.Exists(file) || !extensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
			{
				return null;
			}

			return file;
		}

		return extensions
			.Select(ext => file+ext)
			.FirstOrDefault(File.Exists);
	}

	private static IEnumerable<string> EnumeratePathEnv()
	{
		var pathEnv = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Process);
		if (!string.IsNullOrWhiteSpace(pathEnv))
		{
			var pathEnvSplit = pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
			foreach (var pathDir in pathEnvSplit)
			{
				if (!Directory.Exists(pathDir))
				{
					continue;
				}

				yield return pathDir;
			}
		}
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

		var executablePath = FindBinaryInPath(command);
		if (!string.IsNullOrWhiteSpace(executablePath))
		{
			return new PathBinaryCommand(command, executablePath)
			{
				Args = args
			};
		}

		return new CommandNotFound(command);
	}
}
