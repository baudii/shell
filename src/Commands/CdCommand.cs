namespace codecraftersshell.src.Commands;

public class CdCommand() : ShellCommand("cd")
{
	public override bool Execute()
	{
		var path = Args.FirstOrDefault();
		if (path == "~" && !OperatingSystem.IsWindows())
		{
			var home = Environment.GetEnvironmentVariable("HOME");
			if (!string.IsNullOrWhiteSpace(home))
			{
				Environment.CurrentDirectory = home;
			}
		}
		else if (!Path.Exists(path))
		{
			Console.WriteLine($"cd: {path}: No such file or directory");
		}
		else if (Directory.Exists(path))
		{
			Environment.CurrentDirectory = path;
		}

		return true;
	}
}
