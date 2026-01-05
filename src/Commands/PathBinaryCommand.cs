using codecraftersshell.src.Output;
using System.Diagnostics;

namespace codecraftersshell.src.Commands;

public class PathBinaryCommand(
	IOutputWriter outputWriter,
	IWorkingDirectoryController workingDirectoryController,
	string command,
	string executablePath,
	string[] args)
: ShellCommand(outputWriter, command, args)
{
	public string ExecutablePath => executablePath;
	protected override bool ExecuteCommand()
	{
		var process = new Process();
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.FileName = Command;
		foreach (var arg in Args)
		{
			process.StartInfo.ArgumentList.Add(arg);
		}

		process.StartInfo.WorkingDirectory = workingDirectoryController.Get();
		process.Start();
		process.WaitForExit();

		return true;
	}
}
