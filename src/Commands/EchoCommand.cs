namespace codecraftersshell.src.Commands;

public class EchoCommand(TextWriter outputWriter, string[] args) : ShellCommand(outputWriter, "echo", args)
{
	public override bool Execute()
	{
		OutputWriter.WriteLine(string.Join(' ', Args));
		return true;
	}
}
