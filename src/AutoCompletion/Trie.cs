namespace codecraftersshell.src.AutoCompletion;

public class Trie
{
	private readonly TrieNode _root = new();

	public void Insert(string word)
	{
		var node = _root;
		for (int i = 0; i < word.Length; i++)
		{
			var ch = char.ToLowerInvariant(word[i]);
			if (!node.Next.TryGetValue(ch, out var next))
			{
				next = new TrieNode();
				node.Next[ch] = next;
			}

			node = next;
		}

		node.TerminalString = word;
	}

	public bool TryFind(string word, out string result)
	{
		var node = _root;
		for (int i = 0; i < word.Length; i++)
		{
			var ch = char.ToLowerInvariant(word[i]);
			if (!node.Next.TryGetValue(ch, out var next))
			{
				result = string.Empty;
				return false;
			}

			node = next;
		}

		while (node.TerminalString is null)
		{
			if (node.Next.Count != 1)
			{
				result = string.Empty;
				return false;
			}

			var next = node.Next.First();
			node = next.Value;
		}

		result = node.TerminalString;
		return true;
	}
}
