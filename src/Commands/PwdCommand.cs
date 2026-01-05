namespace codecraftersshell.src.Commands;

public class PwdCommand(
	TextWriter outputWriter,
	IWorkingDirectoryController workingDirectoryController,
	string[] args)
: ShellCommand(outputWriter, "pwd", args)
{
	protected override bool ExecuteCommand()
	{
		OutputWriter.WriteLine(workingDirectoryController.Get());
		return true;
	}
}
