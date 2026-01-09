namespace codecraftersshell.src.Output;

public sealed class OutputWriter(TextWriter outputWriter, TextWriter errorWriter) : IRedirectableOutputWriter
{
	private TextWriter _outputWriter = outputWriter;
	private TextWriter _errorWriter = errorWriter;

	private Stream? _outputStream;
	private Stream? _errorStream;
	public bool IsFinished { get; set; }

	public void WriteLine(string msg, OutputType outputType = OutputType.Output)
	{
		var writer = outputType switch
		{
			OutputType.Error => _errorWriter,
			_ => _outputWriter,
		};

		writer.WriteLine(msg);
		writer.Flush();
	}

	public void RedirectToFile(string file, OutputType outputType = OutputType.Output, RedirectType redirectType = RedirectType.Overwrite)
	{
		Stream? stream;
		if (redirectType is RedirectType.Append)
		{
			stream = File.Open(file, FileMode.Append, FileAccess.Write);
		}
		else
		{
			stream = File.Open(file, FileMode.Create, FileAccess.Write);
		}

		if (outputType is OutputType.Error)
		{
			_errorWriter = new StreamWriter(stream);
			_errorStream = stream;
		}
		else
		{
			_outputWriter = new StreamWriter(stream);
			_outputStream = stream;
		}
	}

	public void RedirectToWriter(TextWriter writer, OutputType outputType = OutputType.Output)
	{
		if (outputType is OutputType.Error)
		{
			_errorWriter = writer;
		}
		else
		{
			_outputWriter = writer;
		}
	}

	public void Dispose()
	{
		_outputStream?.Dispose();
		_errorStream?.Dispose();
	}
}
