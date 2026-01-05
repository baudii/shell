namespace codecraftersshell.src.Commands;

public class EchoCommand(Shell shell) : ShellCommand(shell, "echo")
{
	public override bool Execute()
	{
		Shell.Print(string.Join(' ', Args));
		return true;
	}
}
