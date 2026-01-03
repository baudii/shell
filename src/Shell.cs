namespace codecraftersshell.src;

public class Shell
{
	public static bool ProcessCommand(string? commandAndArgs)
	{
		if (!string.IsNullOrWhiteSpace(commandAndArgs))
		{
			var split = commandAndArgs.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			var command = split[0];
			var args = split[1..];
			switch (command)
			{
				case "exit":
					return false;
				case "echo":
					Console.WriteLine(string.Join(' ', args));
					break;
				default:
					Console.WriteLine($"{commandAndArgs}: command not found");
					break;
			}
		}

		return true;
	}
}
