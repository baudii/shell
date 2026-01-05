namespace codecraftersshell.src.inputparser;

public class CommandData(string command, string[] args)
{
	public string Command => command;
	public string[] Args => args;

	public static CommandData CreateFromRawInput(string input)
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

		return new CommandData(res[0], [.. res[1..]]);
	}
}
