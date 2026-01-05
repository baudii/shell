namespace codecraftersshell.src.Commands;

public class PwdCommand(TextWriter outputWriter, string[] args) : ShellCommand(outputWriter, "pwd", args)
{
	public override bool Execute()
	{
		OutputWriter.WriteLine(Environment.CurrentDirectory);
		return true;
	}
}
