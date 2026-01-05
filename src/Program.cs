using codecraftersshell.src;

var pathEnvResolver = new PathEnvResolver();
var workingDirController = new EnvironmentWorkingDirectory();
var shell = new Shell(Console.Out, pathEnvResolver, workingDirController);
shell.Run();
