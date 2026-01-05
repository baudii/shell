namespace codecraftersshell.src.Commands;

public class PwdCommand(
	TextWriter outputWriter,
	IWorkingDirectoryController workingDirectoryController,
	string[] args)
: ShellCommand(outputWriter, "pwd", args)
{
	public override bool Execute()
	{
		OutputWriter.WriteLine(workingDirectoryController.Get());
		return true;
	}
}
