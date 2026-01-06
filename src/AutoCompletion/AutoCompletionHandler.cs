namespace codecraftersshell.src.AutoCompletion;

public class AutoCompletionHandler : IAutoCompleteHandler
{
	private readonly Trie _trie;
	private bool _tabFlag;
	public AutoCompletionHandler(string[] words)
	{
		_trie = new();
		foreach (var word in words)
		{
			_trie.Insert(word);
		}
	}

	public char[] Separators { get; set; } = [.."abcdefghijklmnopqrstuvwxyz"];

	public string[] GetSuggestions(string text, int index)
	{
		if (_trie.TryFind(text, out var complete))
		{
			return [string.Concat(complete.AsSpan(text.Length), " ")];
		}

		if (!_tabFlag)
		{
			Console.Write("\x07");
		}
		else
		{
			if (_trie.TryFindAll(text, out var allCompletes))
			{
				Console.WriteLine();
				Console.WriteLine(string.Join("  ", allCompletes.OrderBy(x => x)));
				Console.Write($"$ {text}");
			}
		}

		_tabFlag = !_tabFlag;
		return [];
	}
}
