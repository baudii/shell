namespace codecraftersshell.src.Output;

public interface IRedirectableOutputWriter : IOutputWriter, IDisposable
{
	void RedirectToFile(string file, OutputType outputType = OutputType.Output, RedirectType redirectType = RedirectType.Overwrite);
	void RedirectToStream(Stream stream, OutputType outputType = OutputType.Output);
}
