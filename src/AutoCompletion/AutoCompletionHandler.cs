using ReadLine;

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

	public char[] Separators { get; set; } = [.."abcdefghijklmnopqrstuvwxyz1234567890-=[]{};'\".?<>\\:!@#$%^&*()_+"];

	public string[] GetSuggestions(string text, int index)
	{
		if (_trie.TryAutoComplete(text, out var complete))
		{
			_tabFlag = false;
			return [complete[text.Length..]];
		}

		if (!_tabFlag)
		{
			Console.Write("\x07");
		}
		else if(_trie.TryFindAllAutoCompletions(text, out var allCompletes))
		{
			Console.WriteLine();
			Console.WriteLine(string.Join("  ", allCompletes.OrderBy(x => x)));
			Console.Write($"$ {text}");
		}

		_tabFlag = !_tabFlag;
		return [];
	}
}
