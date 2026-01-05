using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class EchoCommand(IOutputWriter outputWriter, string[] args) : ShellCommand(outputWriter, "echo", args)
{
	protected override bool ExecuteCommand()
	{
		OutputWriter.WriteOutput(Args[0]);
		return true;
	}
}
