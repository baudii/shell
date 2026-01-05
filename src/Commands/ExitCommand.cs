namespace codecraftersshell.src.Commands;

public class ExitCommand(TextWriter outputWriter, string[] args) : ShellCommand(outputWriter, "exit", args)
{
	protected override bool ExecuteCommand()
	{
		return false;
	}
}
