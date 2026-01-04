using System.Diagnostics;

namespace codecraftersshell.src.Commands;

public class PathBinaryCommand(Shell shell, string command, string executablePath) : ShellCommand(shell, command)
{
	public override bool Execute()
	{
		var process = new Process();
		process.StartInfo.FileName = Command;
		foreach (var arg in Args)
		{
			process.StartInfo.ArgumentList.Add($"'{arg}'");
		}

		process.StartInfo.WorkingDirectory = Environment.CurrentDirectory;
		process.Start();
		process.WaitForExit();

		return true;
	}
}
