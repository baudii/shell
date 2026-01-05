namespace codecraftersshell.src.Commands;

public class CommandNotFound(TextWriter outputWriter, string command, string[] args) : ShellCommand(outputWriter, command, args)
{
	protected override bool ExecuteCommand()
	{
		OutputWriter.WriteLine($"{Command}: command not found");
		return true;
	}
}
