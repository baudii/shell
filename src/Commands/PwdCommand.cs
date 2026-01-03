namespace codecraftersshell.src.Commands;

public class PwdCommand() : ShellCommand("pwd")
{
	public override bool Execute()
	{
		Console.WriteLine(Environment.CurrentDirectory);
		return true;
	}
}
