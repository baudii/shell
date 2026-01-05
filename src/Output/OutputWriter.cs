namespace codecraftersshell.src.Output;

public class OutputWriter(TextWriter outputWriter, TextWriter errorWriter) : IOutputWriter
{
	private TextWriter _outputWriter = outputWriter;
	private TextWriter _errorWriter = errorWriter;
	public void WriteOutput(string msg)
	{
		_outputWriter.WriteLine(msg);
		_outputWriter.Flush();
	}

	public void WriteError(string msg)
	{
		_errorWriter.WriteLine(msg);
		_errorWriter.Flush();
	}

	public void RedirectOutput(TextWriter output)
	{
		_outputWriter = output;
	}

	public void RedirectError(TextWriter error)
	{
		_errorWriter = error;
	}
}
