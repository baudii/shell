namespace codecraftersshell.src.Commands;

public class ExitCommand(Shell shell) : ShellCommand(shell, "exit")
{
	public override bool Execute()
	{
		return false;
	}
}
