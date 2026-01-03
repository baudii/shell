using codecraftersshell.src;

var pathEnvResolver = new PathEnvResolver();
var shell = new Shell(Console.Out, pathEnvResolver);
while (true)
{
	//Console.Write(Environment.CurrentDirectory);
	Console.Write("$ ");
	var command = Console.ReadLine();
	if (!shell.ProcessCommand(command))
	{
		break;
	}
}