using System.Diagnostics;

namespace codecraftersshell.src.Commands;

public class PathBinaryCommand(string command, string executablePath) : ShellCommand(command)
{
	public override bool Execute()
	{
		var process = new Process();
		process.StartInfo.FileName = executablePath;
		process.StartInfo.Arguments = string.Join(' ', Args);
		process.Start();
		process.WaitForExit();

		return true;
	}
}
