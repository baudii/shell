namespace codecraftersshell.src;

public class PathEnvResolver : IPathEnvResolver
{
	private readonly Dictionary<string, string> _commandToPath;

	public PathEnvResolver()
	{
		_commandToPath = [];
		foreach (var file in EnumerateAllExecutables())
		{
			var key = Path.GetFileNameWithoutExtension(file);
			_commandToPath.TryAdd(key, file);
		}
	}

	public string? ResolveCommand(string command)
	{
		return _commandToPath.GetValueOrDefault(command);
	}

	public ICollection<string> GetAllExecutables()
	{
		return _commandToPath.Keys;
	}

	private static HashSet<string> GetWindowsExtensions()
	{
		var pathExtEnv = Environment.GetEnvironmentVariable("PATHEXT");
		if (string.IsNullOrWhiteSpace(pathExtEnv))
		{
			pathExtEnv = ".COM;.EXE;.BAT;.CMD";
		}

		var normalizedExtensions = pathExtEnv
			.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Select(ext => ext.StartsWith('.') ? ext : '.' + ext)
			.Select(ext => ext.ToLower())
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToHashSet();

		return normalizedExtensions;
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

	private static IEnumerable<string> EnumerateAllExecutables()
	{
		var pathEnumerable = EnumeratePathEnv();
		var extensions = GetWindowsExtensions();
		foreach (var dir in pathEnumerable)
		{
			foreach (var file in Directory.EnumerateFiles(dir))
			{
				if (OperatingSystem.IsWindows())
				{
					var fileExt = Path.GetExtension(file);
					if (extensions.Contains(fileExt))
					{
						yield return file;
					}
				}
				else
				{
					var fileMode = File.GetUnixFileMode(file);
					if ((fileMode & (UnixFileMode.OtherExecute | UnixFileMode.GroupExecute | UnixFileMode.UserExecute)) != 0)
					{
						yield return file;
					}
				}
			}
		}
	}
}
