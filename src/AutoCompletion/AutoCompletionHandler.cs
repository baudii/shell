namespace codecraftersshell.src.AutoCompletion;

public class AutoCompletionHandler : IAutoCompleteHandler
{
	private readonly Trie _trie;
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

		return ["\x07"];
	}
}
