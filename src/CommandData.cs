using codecraftersshell.src.Output;
using System.IO.Pipelines;

namespace codecraftersshell.src;

public sealed class CommandData(string command, string[] args, Func<IRedirectableOutputWriter> writerFactory, Pipe? pipe)
	: IDisposable
{
	public string Command => command;
	public string[] Args => args;
	public Pipe? Pipe => pipe;
	public IRedirectableOutputWriter Writer { get; } = writerFactory.Invoke();
	public void Dispose()
	{
		(Writer as IDisposable)?.Dispose();
	}
}