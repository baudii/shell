using codecraftersshell.src;

while (true)
{
	//Console.Write(Environment.CurrentDirectory);
	Console.Write("$ ");
	var command = Console.ReadLine();
	if (!Shell.ProcessCommand(command))
	{
		break;
	}
}