namespace codecraftersshell.src.Commands;

public class CdCommand(Shell shell) : ShellCommand(shell, "cd")
{
	public override bool Execute()
	{
		var path = Args.FirstOrDefault();
		if (path == "~")
		{
			var home = Environment.GetEnvironmentVariable("HOME");
			if (string.IsNullOrWhiteSpace(home))
			{
				home = Environment.GetEnvironmentVariable("USERPROFILE");
			}

			if (!string.IsNullOrWhiteSpace(home))
			{
				Environment.CurrentDirectory = home;
			}
		}
		else if (!Path.Exists(path))
		{
			Shell.Print($"cd: {path}: No such file or directory");
		}
		else if (Directory.Exists(path))
		{
			Environment.CurrentDirectory = path;
		}

		return true;
	}
}
