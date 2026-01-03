namespace codecraftersshell.src.Commands;

public class TypeCommand() : ShellCommand("type")
{
	public override bool Execute()
	{
		var command = string.Join(' ', Args);
		if (Shell.Commands.ContainsKey(command))
		{
			Console.WriteLine($"{command} is a shell builtin");
		}
		else
		{
			if (!FindInPath(command))
			{
				Console.WriteLine($"{command}: not found");
			}
		}

		return true;
	}

	private static bool FindInPath(string command)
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

				var attr = File.GetAttributes(pathDir);
				if ((attr & FileAttributes.Directory) != 0)
				{
					var files = Directory
						.EnumerateFiles(pathDir, $"{command}*");

					var commandFile = files.FirstOrDefault(f => Path.GetFileName(f) == command || Path.GetFileName(f) == $"{command}.exe");
					if (!string.IsNullOrEmpty(commandFile))
					{
						if (!OperatingSystem.IsWindows())
						{
							var fileMode = File.GetUnixFileMode(commandFile);
							if ((fileMode & (UnixFileMode.OtherExecute | UnixFileMode.GroupExecute | UnixFileMode.UserExecute)) == 0)
							{
								continue;
							}
						}
						
						Console.WriteLine($"{command} is {commandFile}");
						return true;
					}
				}
			}
		}

		return false;
	}
}
