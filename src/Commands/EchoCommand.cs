namespace codecraftersshell.src.Commands;

public class EchoCommand() : ShellCommand("echo")
{
	public override bool Execute()
	{
		Console.WriteLine(string.Join(' ', Args));
		return true;
	}
}
