namespace codecraftersshell.src.InputParser;

public sealed class SingleQuotesParseState(List<char> cur, List<string> res) : IState
{
	public IState HandleChar(char c)
	{
		if (c == '\'')
		{
			return new NormalParseState(cur, res);
		}

		cur.Add(c);
		return this;
	}
}
