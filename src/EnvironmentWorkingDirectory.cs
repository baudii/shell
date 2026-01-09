namespace codecraftersshell.src;

public class EnvironmentWorkingDirectory : IWDController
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
