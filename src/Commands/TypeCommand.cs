namespace codecraftersshell.src.Commands;

public class TypeCommand() : ShellCommand("type")
{
	public override bool Execute()
	{
		if (Args.Length != 1 || !Shell.Commands.TryGetValue(Args[0], out var command))
		{
			Console.WriteLine($"{string.Join(' ', Args)}: command not found");
		}
		else
		{
			Console.WriteLine($"{command.Command} is a shell builtin");
		}

		return true;
	}
}
