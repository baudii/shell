using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class PwdCommand(
	IOutputWriter outputWriter,
	IWorkingDirectoryController workingDirectoryController,
	string[] args)
: ShellCommand(outputWriter, "pwd", args)
{
	protected override bool ExecuteCommand()
	{
		OutputWriter.WriteOutput(workingDirectoryController.Get());
		return true;
	}
}
