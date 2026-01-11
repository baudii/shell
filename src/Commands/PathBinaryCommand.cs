using codecraftersshell.src.Output;
using System.Diagnostics;

namespace codecraftersshell.src.Commands;

public sealed class PathBinaryCommand : ShellCommand, IDisposable
{
	private readonly Process _process;
	private readonly IWDController _wdController;

	public PathBinaryCommand(
		CommandData commandData,
		IWDController wdController,
		string executablePath) : base(commandData)
	{
		ExecutablePath = executablePath;
		_wdController = wdController;
		_process = new Process();
		InitProcess();
	}

	public string ExecutablePath { get; }

	protected override bool ExecuteCommand()
	{
		_process.Start();

		CancellationTokenSource cts = new();
		if (CommandData.Pipe is not null)
		{
			var readStream = CommandData.Pipe.Reader.AsStream();
			var stdin = _process.StandardInput;
			stdin.AutoFlush = true;
			Task.Run(async () =>
			{
				await using (readStream)
				{
					await readStream.CopyToAsync(stdin.BaseStream, cts.Token);
				}

				_process.StandardInput.Dispose();
			});
		}

		var outTask = PumpTextAsync(_process.StandardOutput.BaseStream, CommandData.Writer.GetWriter(OutputType.Output), cts.Token);
		var errTask = PumpTextAsync(_process.StandardError.BaseStream, CommandData.Writer.GetWriter(OutputType.Error), cts.Token);

		_process.WaitForExit();
		Task.WhenAll(outTask, errTask).Wait();

		cts.Cancel();
		cts.Dispose();

		return true;
	}

	private void InitProcess()
	{
		_process.StartInfo.FileName = CommandData.Command;
		foreach (var arg in CommandData.Args)
		{
			_process.StartInfo.ArgumentList.Add(arg);
		}

		_process.StartInfo.UseShellExecute = false;
		_process.StartInfo.WorkingDirectory = _wdController.Get();

		_process.StartInfo.RedirectStandardOutput = true;
		_process.StartInfo.RedirectStandardError = true;
		_process.StartInfo.RedirectStandardInput = true;
	}

	static async Task PumpTextAsync(Stream src, TextWriter dst, CancellationToken ct)
	{
		using var reader = new StreamReader(src);
		while (!reader.EndOfStream && !ct.IsCancellationRequested)
		{
			var line = await reader.ReadLineAsync(ct);
			if (line is null)
			{
				break;
			}

			await dst.WriteLineAsync(line);
			await dst.FlushAsync(ct);
		}
	}

	public void Dispose()
	{
		_process.Dispose();
	}
}
