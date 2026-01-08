namespace codecraftersshell.src.InputParsers;

public static class InputParser
{
	public static List<string> ParseRawInput(string input)
	{
		var cur = new List<char>();
		var res = new List<string>();
		IState curState = new NormalParseState(cur);
		foreach (var ch in input)
		{
			if (curState is NormalParseState && char.IsWhiteSpace(ch))
			{
				Flush(cur, res);
				continue;
			}

			var newState = curState.HandleChar(ch);
			curState = newState;
		}

		if (cur.Count > 0)
		{
			res.Add(new string([.. cur]));
		}

		return res;
	}

	private static void Flush(List<char> cur, List<string> res)
	{
		if (cur.Count == 0)
		{
			return;
		}

		var word = new string([..cur]);
		res.Add(word);
		cur.Clear();
	}
}
