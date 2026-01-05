using System.Diagnostics;

namespace codecraftersshell.src.Commands;

public class PathBinaryCommand(TextWriter outputWriter, string command, string executablePath, string[] args) : ShellCommand(outputWriter, command, args)
{
	public string ExecutablePath => executablePath;
	public override bool Execute()
	{
		var process = new Process();
		process.StartInfo.FileName = Command;
		foreach (var arg in Args)
		{
			process.StartInfo.ArgumentList.Add(arg);
		}

		process.StartInfo.WorkingDirectory = Environment.CurrentDirectory;
		process.Start();
		process.WaitForExit();

		return true;
	}
}
