namespace codecraftersshell.src.Output;

public interface IOutputWriter
{
	void WriteOutput(string msg);
	void WriteError(string msg);
	void RedirectOutput(TextWriter output);
	void RedirectError(TextWriter error);
}
