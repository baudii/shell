namespace codecraftersshell.src.Output;

public interface IOutputWriter
{
	void WriteLine(string msg, OutputType outputType = OutputType.Output);
}
