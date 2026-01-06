using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public abstract class ShellCommand(
	IOutputWriter outputWriter, string command, string[] args) : IDisposable
{
	private bool _disposed = false;
	protected IOutputWriter OutputWriter => outputWriter;
	public string Command => command;
	public string[] Args => args;

	protected abstract bool ExecuteCommand();

	public bool Execute()
	{
		return ExecuteCommand();
	}

	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}

		if (disposing)
		{
			(OutputWriter as IDisposable)?.Dispose();
		}

		_disposed = true;
	}
}
