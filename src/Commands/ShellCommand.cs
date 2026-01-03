namespace codecraftersshell.src.Commands;

public abstract class ShellCommand(Shell shell, string command)
{
	protected Shell Shell => shell;
	public string Command => command;
	public string[] Args { get; set; } = [];

	public abstract bool Execute();
}
