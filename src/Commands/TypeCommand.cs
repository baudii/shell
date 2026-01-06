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
			OutputWriter.WriteLine($"{command} is a shell builtin");
		}
		else
		{
			var commandFile = pathEnvResolver.ResolveCommand(command);
			if (!string.IsNullOrEmpty(commandFile))
			{
				OutputWriter.WriteLine($"{command} is {commandFile}");
			}
			else
			{
				OutputWriter.WriteLine($"{command}: not found", OutputType.Error);
			}
		}

		return true;
	}
}
