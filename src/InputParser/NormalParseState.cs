namespace codecraftersshell.src.inputparser;

public sealed class NormalParseState(List<char> cur, List<string> res) : InputParseState
{
	public override InputParseState HandleChar(char c)
	{
		if (c == '\\')
		{
			return new EscapeParseState(this, cur);
		}

		if (c == '"')
		{
			return new DoubleQuotesParseState(cur, res);
		}

		if (c == '\'')
		{
			return new SingleQuotesParseState(cur, res);
		}

		if (char.IsWhiteSpace(c))
		{
			if (cur.Count > 0)
			{
				res.Add(new string([.. cur]));
				cur.Clear();
			}

			return this;
		}

		cur.Add(c);
		return this;
	}
}
