namespace codecraftersshell.src.Output;

public interface ICompletable
{
	bool IsCompleted { get; }
	Action? OnComplete { get; set; }
	void Complete();
}
