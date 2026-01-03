namespace codecraftersshell.src.Commands;

public class PwdCommand(Shell shell) : ShellCommand(shell, "pwd")
{
	public override bool Execute()
	{
		Shell.Print(Environment.CurrentDirectory);
		return true;
	}
}
