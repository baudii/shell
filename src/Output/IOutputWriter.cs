namespace codecraftersshell.src.Output;

public interface IOutputWriter : ICompletable
{
	void WriteLine(string msg, OutputType outputType = OutputType.Output);
	StreamWriter GetWriter(OutputType outputType);
}
