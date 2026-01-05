namespace codecraftersshell.src.Commands;

public class EchoCommand(TextWriter outputWriter, string[] args) : ShellCommand(outputWriter, "echo", args)
{
	protected override bool ExecuteCommand()
	{
		OutputWriter.WriteLine(string.Join(' ', Args));
		return true;
	}
}
