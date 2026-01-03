namespace codecraftersshell.src.Commands;

public class CommandNotFound(string command) : ShellCommand(command)
{
	public override bool Execute()
	{
		Console.WriteLine($"{Command}: command not found");
		return true;
	}
}
