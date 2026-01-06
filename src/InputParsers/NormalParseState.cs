namespace codecraftersshell.src.InputParsers;

public sealed class NormalParseState(List<char> cur) : IState
{
	public IState HandleChar(char c)
	{
		if (char.IsWhiteSpace(c))
		{
			throw new ArgumentException($"Whitespace is not allowed");
		}

		if (c == '\\')
		{
			return new EscapeParseState(this, cur);
		}

		if (c == '"')
		{
			return new DoubleQuotesParseState(cur);
		}

		if (c == '\'')
		{
			return new SingleQuotesParseState(cur);
		}

		cur.Add(c);
		return this;
	}
}
