namespace codecraftersshell.src.Commands;

public class TypeCommand() : ShellCommand("type")
{
	public override bool Execute()
	{
		var command = string.Join(' ', Args);
		if (Shell.Commands.ContainsKey(command))
		{
			Console.WriteLine($"{command} is a shell builtin");
		}
		else
		{
			var commandFile = Shell.FindBinaryInPath(command);
			if (!string.IsNullOrEmpty(commandFile))
			{
				Console.WriteLine($"{command} is {commandFile}");
			}
			else
			{
				Console.WriteLine($"{command}: not found");
			}
		}

		return true;
	}
}
