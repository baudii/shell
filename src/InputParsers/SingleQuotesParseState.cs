namespace codecraftersshell.src.InputParsers;

public sealed class SingleQuotesParseState(List<char> cur) : IState
{
	public IState HandleChar(char c)
	{
		if (c == '\'')
		{
			return new NormalParseState(cur);
		}

		cur.Add(c);
		return this;
	}
}
