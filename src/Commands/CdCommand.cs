using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class CdCommand(
	IOutputWriter outputWriter,
	IWorkingDirectoryController workingDirectoryController,
	string[] args)
: ShellCommand(outputWriter, "cd", args)
{
	protected override bool ExecuteCommand()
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
				workingDirectoryController.Set(home);
			}
		}
		else if (!Path.Exists(path))
		{
			OutputWriter.WriteLine($"cd: {path}: No such file or directory", OutputType.Error);
		}
		else if (Directory.Exists(path))
		{
			workingDirectoryController.Set(path);
		}

		return true;
	}
}
