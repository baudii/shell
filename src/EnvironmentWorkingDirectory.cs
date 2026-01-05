namespace codecraftersshell.src;

public class EnvironmentWorkingDirectory : IWorkingDirectoryController
{
	public string Get()
	{
		return Environment.CurrentDirectory;
	}

	public void Set(string path)
	{
		Environment.CurrentDirectory = path;
	}
}
