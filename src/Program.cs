using codecraftersshell.src;

var pathEnvResolver = new PathEnvResolver();
var workingDirController = new EnvironmentWorkingDirectory();
var shell = new Shell(Console.Out, pathEnvResolver, workingDirController);
while (true)
{
	//Console.Write(Environment.CurrentDirectory);
	Console.Write("$ ");
	var command = Console.ReadLine();
	if (!shell.ProcessInput(command))
	{
		break;
	}
}