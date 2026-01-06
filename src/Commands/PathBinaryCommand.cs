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
		process.StartInfo.FileName = Command;
		foreach (var arg in Args)
		{
			process.StartInfo.ArgumentList.Add(arg);
		}

		process.StartInfo.WorkingDirectory = workingDirectoryController.Get();
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.RedirectStandardError = true;

		process.OutputDataReceived += OutputDataReceivedHandler;
		process.ErrorDataReceived += ErrorDataReceivedHandler;
		process.Start();
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();
		process.WaitForExit();

		return true;
	}

	private void OutputDataReceivedHandler(object sender, DataReceivedEventArgs e)
	{
		if (e.Data is null)
		{
			return;
		}

		OutputWriter.WriteLine(e.Data);
	}

	private void ErrorDataReceivedHandler(object sender, DataReceivedEventArgs e)
	{
		if (e.Data is null)
		{
			return;
		}

		OutputWriter.WriteLine(e.Data, OutputType.Error);
	}
}
