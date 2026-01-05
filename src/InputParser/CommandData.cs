namespace codecraftersshell.src.InputParser;

public class CommandData(string command, string[] args)
{
	public string Command => command;
	public string[] Args => args;

	public static CommandData CreateFromRawInput(string input)
	{
		var cur = new List<char>();
		var res = new List<string>();
		IState curState = new NormalParseState(cur);
		foreach (var ch in input)
		{
			if (char.IsWhiteSpace(ch))
			{
				Flush(cur, res);
			}

			var newState = curState.HandleChar(ch);
			curState = newState;
		}

		if (cur.Count > 0)
		{
			res.Add(new string([.. cur]));
		}

		return new CommandData(res[0], [.. res[1..]]);
	}

	private static void Flush(List<char> cur, List<string> res)
	{
		if (cur.Count == 0)
		{
			return;
		}

		res.Add(new string([.. cur]));
		cur.Clear();
	}
}
