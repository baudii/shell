using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class PwdCommand(CommandData commandData, IWDController wdController)
: ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		CommandData.Writer.WriteLine(wdController.Get());
		return true;
	}
}
