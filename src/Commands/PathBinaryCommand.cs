using codecraftersshell.src.Output;
using System.Diagnostics;

namespace codecraftersshell.src.Commands;

public class PathBinaryCommand(
	IOutputWriter outputWriter,
	IWorkingDirectoryController workingDirectoryController,
	CommandData commandData,
	string executablePath)
: ShellCommand(outputWriter, commandData.Command, commandData.Args)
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

		process.StartInfo.UseShellExecute = false;
		process.StartInfo.WorkingDirectory = workingDirectoryController.Get();
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.RedirectStandardInput = true;

		process.OutputDataReceived += OutputDataReceivedHandler;
		process.ErrorDataReceived += ErrorDataReceivedHandler;

		process.Start();

		if (commandData.StdinWriter != null)
		{
			var input = commandData.StdinWriter.ToString();
			using var stdin = process.StandardInput;
			stdin.Write(input);
		}

		process.BeginOutputReadLine();
		process.BeginErrorReadLine();
		process.WaitForExit();

		commandData.StdinWriter?.Dispose();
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
