namespace codecraftersshell.src.inputparser;

public static class InputParser
{
	public static string[] SplitShellInput(string input)
	{
		var cur = new List<char>();
		var res = new List<string>();
		InputParseState curState = new NormalParseState(cur, res);
		foreach (var ch in input)
		{
			var newState = curState.HandleChar(ch);
			curState = newState;
		}

		if (cur.Count > 0)
		{
			res.Add(new string([.. cur]));
		}

		return [..res];
	}
}
