namespace codecraftersshell.src.Output;

public interface IOutputWriter
{
	bool IsFinished { get; set; }
	void WriteLine(string msg, OutputType outputType = OutputType.Output);
}
