

namespace codecraftersshell.src.Output;

public sealed class OutputWriter(TextWriter outputWriter, TextWriter errorWriter)
	: IRedirectableOutputWriter
{
	private TextWriter _outputWriter = outputWriter;
	private TextWriter _errorWriter = errorWriter;

	public bool IsCompleted { get; private set; }
	public Action? OnComplete { get; set; }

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

	public TextWriter GetWriter(OutputType outputType)
	{
		return outputType == OutputType.Output ? _outputWriter : _errorWriter;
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

		RedirectToStream(stream, outputType);
	}

	public void RedirectToStream(Stream stream, OutputType outputType = OutputType.Output)
	{
		var writer = new StreamWriter(stream);
		RedirectToWriter(writer, outputType);
	}

	public void Dispose()
	{
		_outputWriter?.Dispose();
		_errorWriter?.Dispose();
	}

	public void Complete()
	{
		IsCompleted = true;
		OnComplete?.Invoke();
	}

	private void RedirectToWriter(TextWriter writer, OutputType outputType = OutputType.Output)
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
}
