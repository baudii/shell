namespace codecraftersshell.src.Commands;

public class TypeCommand(
	TextWriter outputWriter,
	Shell shell,
	IPathEnvResolver pathEnvResolver,
	string[] args)
: ShellCommand(outputWriter, "type", args)
{
	public override bool Execute()
	{
		var command = string.Join(' ', Args);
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
				OutputWriter.WriteLine($"{command}: not found");
			}
		}

		return true;
	}
}
