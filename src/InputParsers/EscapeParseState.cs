namespace codecraftersshell.src.InputParsers;

public sealed class EscapeParseState(IState previousState, List<char> cur) : IState
{
	public IState HandleChar(char c)
	{
		cur.Add(c);
		return previousState;
	}
}
