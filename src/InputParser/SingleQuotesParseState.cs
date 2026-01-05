namespace codecraftersshell.src.inputparser;

public sealed class SingleQuotesParseState(List<char> cur, List<string> res) : InputParseState
{
	public override InputParseState HandleChar(char c)
	{
		if (c == '\'')
		{
			return new NormalParseState(cur, res);
		}

		cur.Add(c);
		return this;
	}
}
