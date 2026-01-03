using System.Diagnostics;

namespace codecraftersshell.src.Commands;

public class PathBinaryCommand(Shell shell, string command, string executablePath) : ShellCommand(shell, command)
{
	public override bool Execute()
	{
		var process = new Process();
		process.StartInfo.FileName = Command;
		process.StartInfo.Arguments = string.Join(' ', Args);
		process.StartInfo.WorkingDirectory = Environment.CurrentDirectory;
		process.Start();
		process.WaitForExit();

		return true;
	}
}
