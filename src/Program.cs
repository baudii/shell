using codecraftersshell.src;

Shell.WorkingDirectory = Environment.CurrentDirectory;

while (true)
{
	Console.Write("$ ");
	var command = Console.ReadLine();
	if (!Shell.ProcessCommand(command))
	{
		break;
	}
}