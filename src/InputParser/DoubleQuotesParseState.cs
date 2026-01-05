namespace codecraftersshell.src.inputparser;

public sealed class DoubleQuotesParseState(List<char> cur, List<string> res) : InputParseState
{
	private readonly char[] _ignoreEscape = ['$', '"', '\\', '`', 'n'];
	private bool _escapeSeen = false;

	public override InputParseState HandleChar(char c)
	{
		if (_escapeSeen)
		{
			HandleEscape(c);
			_escapeSeen = false;
			return this;
		}

		if (c == '\\')
		{
			_escapeSeen = true;
			return this;
		}

		if (c == '"')
		{
			return new NormalParseState(cur, res);
		}

		cur.Add(c);
		return this;
	}

	private void HandleEscape(char c)
	{
		if (_ignoreEscape.Contains(c))
		{
			if (c == 'n')
			{
				cur.Add('\n');
			}
			else
			{
				cur.Add(c);
			}
		}
		else
		{
			cur.Add('\\');
			cur.Add(c);
		}
	}
}
