using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class TypeCommand(
	CommandData commandData,
	Shell shell,
	IPathEnvResolver pathEnvResolver)
: ShellCommand(commandData)
{
	protected override bool ExecuteCommand()
	{
		foreach (var command in CommandData.Args)
		{
			if (shell.IsCommandBuiltIn(command))
			{
				CommandData.Writer.WriteLine($"{command} is a shell builtin");
			}
			else
			{
				var commandFile = pathEnvResolver.ResolveCommand(command);
				if (!string.IsNullOrEmpty(commandFile))
				{
					CommandData.Writer.WriteLine($"{command} is {commandFile}");
				}
				else
				{
					CommandData.Writer.WriteLine($"{command}: not found", OutputType.Error);
				}
			}
		}

		return true;
	}
}
