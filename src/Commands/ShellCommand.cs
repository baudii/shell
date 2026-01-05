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
		string? destination = null;
		for (int i = 0; i < Args.Length; i++)
		{
			if (Args[i] is ">" or "1>")
			{
				if (i + 1 < Args.Length)
				{
					destination = Args[i + 1];
					args = args[..i];
				}

				break;
			}
		}

		Stream? stream = null;
		if (!string.IsNullOrWhiteSpace(destination))
		{
			stream = File.Open(destination, FileMode.OpenOrCreate, FileAccess.ReadWrite);
			var writer = new StreamWriter(stream);
			OutputWriter.RedirectOutput(writer);
		}

		var ret = ExecuteCommand();
		stream?.Dispose();
		return ret;
	}
}
