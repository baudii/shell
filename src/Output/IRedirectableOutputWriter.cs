namespace codecraftersshell.src.Output;

public interface IRedirectableOutputWriter : IOutputWriter, IDisposable
{
	void RedirectToFile(string file, OutputType outputType = OutputType.Output, RedirectType redirectType = RedirectType.Overwrite);
	void RedirectToWriter(TextWriter writer, OutputType outputType = OutputType.Output);
}
