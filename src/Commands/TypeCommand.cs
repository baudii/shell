using codecraftersshell.src.Output;

namespace codecraftersshell.src.Commands;

public class TypeCommand(
	IOutputWriter outputWriter,
	Shell shell,
	IPathEnvResolver pathEnvResolver,
	string[] args)
: ShellCommand(outputWriter, "type", args)
{
	protected override bool ExecuteCommand()
	{
		var command = Args[0];
		if (shell.IsCommandBuiltIn(command))
		{
			OutputWriter.WriteOutput($"{command} is a shell builtin");
		}
		else
		{
			var commandFile = pathEnvResolver.ResolveCommand(command);
			if (!string.IsNullOrEmpty(commandFile))
			{
				OutputWriter.WriteOutput($"{command} is {commandFile}");
			}
			else
			{
				OutputWriter.WriteError($"{command}: not found");
			}
		}

		return true;
	}
}
