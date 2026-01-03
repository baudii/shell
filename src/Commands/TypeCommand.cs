namespace codecraftersshell.src.Commands;

public class TypeCommand(Shell shell, IPathEnvResolver pathEnvResolver) : ShellCommand(shell, "type")
{
	public override bool Execute()
	{
		var command = string.Join(' ', Args);
		if (Shell.IsCommandBuiltIn(command))
		{
			Shell.Print($"{command} is a shell builtin");
		}
		else
		{
			var commandFile = pathEnvResolver.ResolveCommand(command);
			if (!string.IsNullOrEmpty(commandFile))
			{
				Shell.Print($"{command} is {commandFile}");
			}
			else
			{
				Shell.Print($"{command}: not found");
			}
		}

		return true;
	}
}
