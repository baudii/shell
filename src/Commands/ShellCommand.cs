using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public abstract class ShellCommand(
	IOutputWriter outputWriter, string command, string[] args)
{
	protected IOutputWriter OutputWriter => outputWriter;
	public string Command => command;
	public string[] Args => args;

	protected abstract bool ExecuteCommand();

	public bool Execute()
	{
		Stream? outputStream = null;
		Stream? errorStream = null;
		for (int i = 0; i < Args.Length; i++)
		{
			if (Args[i] is ">" or "1>")
			{
				if (i + 1 < Args.Length)
				{
					var destination = Args[i + 1];
					outputStream = File.Open(destination, FileMode.OpenOrCreate, FileAccess.ReadWrite);
					var writer = new StreamWriter(outputStream);
					OutputWriter.RedirectOutput(writer);
				}

				args = args[..i];
				break;
			}

			if (Args[i] is "2>")
			{
				if (i + 1 < Args.Length)
				{
					var destination = Args[i + 1];
					errorStream = File.Open(destination, FileMode.OpenOrCreate, FileAccess.ReadWrite);
					var writer = new StreamWriter(errorStream);
					OutputWriter.RedirectError(writer);
				}

				args = args[..i];
				break;
			}
		}

		var res = ExecuteCommand();
		outputStream?.Dispose();
		errorStream?.Dispose();
		return res;
	}
}
