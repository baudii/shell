namespace codecraftersshell.src.Commands;

public abstract class ShellCommand(string command)
{
	public string Command => command;
	public string[] Args { get; set; } = [];

	public abstract bool Execute();
}
