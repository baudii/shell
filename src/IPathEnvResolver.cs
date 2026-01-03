namespace codecraftersshell.src;

public interface IPathEnvResolver
{
	string? ResolveCommand(string command);
}
