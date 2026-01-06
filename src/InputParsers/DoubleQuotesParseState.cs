namespace codecraftersshell.src.InputParsers;

public sealed class DoubleQuotesParseState(List<char> cur) : IState
{
	private readonly char[] _ignoreEscape = ['$', '"', '\\', '`'];
	private bool _escapeSeen = false;

	public IState HandleChar(char c)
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
			return new NormalParseState(cur);
		}

		cur.Add(c);
		return this;
	}

	private void HandleEscape(char c)
	{
		if (_ignoreEscape.Contains(c))
		{
			cur.Add(c);
		}
		else
		{
			cur.Add('\\');
			cur.Add(c);
		}
	}
}
