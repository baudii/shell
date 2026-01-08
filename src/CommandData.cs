using codecraftersshell.src.Output;

namespace codecraftersshell.src;

public record struct CommandData(string Command, string[] Args, IOutputWriter Writer, StringWriter? StdinWriter);
