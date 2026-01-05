using codecraftersshell.src;
using codecraftersshell.src.Output;

var pathEnvResolver = new PathEnvResolver();
var workingDirController = new EnvironmentWorkingDirectory();
var shell = new Shell(pathEnvResolver, workingDirController, () => new OutputWriter(Console.Out, Console.Error));
shell.Run();
