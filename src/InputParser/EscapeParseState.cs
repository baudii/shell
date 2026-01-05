namespace codecraftersshell.src.inputparser;

public sealed class EscapeParseState(InputParseState previousState, List<char> cur) : InputParseState
{
	public override InputParseState HandleChar(char c)
	{
		cur.Add(c);
		return previousState;
	}
}
