namespace codecraftersshell.src.Commands;

public class ExitCommand(TextWriter outputWriter, string[] args) : ShellCommand(outputWriter, "exit", args)
{
	public override bool Execute()
	{
		return false;
	}
}
