namespace codecraftersshell.src.Commands;

public class CommandNotFound(Shell shell, string command) : ShellCommand(shell, command)
{
	public override bool Execute()
	{
		Shell.Print($"{Command}: command not found");
		return true;
	}
}
