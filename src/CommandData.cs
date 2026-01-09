using codecraftersshell.src.Output;

namespace codecraftersshell.src;

public record struct CommandData(string Command, string[] Args, Func<IRedirectableOutputWriter> WriterFactory, IRedirectableOutputWriter? StdinWriter) : IDisposable
{
	public readonly IRedirectableOutputWriter Writer { get; } = WriterFactory.Invoke();
	public readonly void Dispose()
	{
		StdinWriter?.Dispose();
		(Writer as IDisposable)?.Dispose();
	}
}