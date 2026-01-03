namespace codecraftersshell.src;

public class Shell
{
	public static bool ProcessCommand(string? command)
	{
		switch (command)
		{
			case "exit":
				return false;
			default:
				Console.WriteLine($"{command}: command not found");
				break;
		}

		return true;
	}
}
