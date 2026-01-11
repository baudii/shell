using codecraftersshell.src;
using codecraftersshell.src.Output;

var pathEnvResolver = new PathEnvResolver();
var workingDirController = new EnvironmentWorkingDirectory();
var outputWriterFactory = () => new OutputWriter(new StreamWriter(Console.OpenStandardOutput()), new StreamWriter(Console.OpenStandardError()));
var shell = new Shell(pathEnvResolver, workingDirController, outputWriterFactory);
await shell.Run();
