using codecraftersshell.src;
using codecraftersshell.src.Output;

var pathEnvResolver = new PathEnvResolver();
var workingDirController = new EnvironmentWorkingDirectory();
var outputWriterFactory = () => new OutputWriter(Console.Out, Console.Error);
var shell = new Shell(pathEnvResolver, workingDirController, outputWriterFactory);
await shell.Run();
