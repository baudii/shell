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

		node.IsTerminal = true;
	}

	public bool TryFind(string word, out string result)
	{
		List<char> ret = [];
		var node = _root;
		for (int i = 0; i < word.Length; i++)
		{
			var ch = char.ToLowerInvariant(word[i]);
			if (!node.Next.TryGetValue(ch, out var next))
			{
				result = string.Empty;
				return false;
			}

			ret.Add(ch);
			node = next;
		}

		while (!node.IsTerminal)
		{
			if (node.Next.Count != 1)
			{
				result = string.Empty;
				return false;
			}

			var next = node.Next.First();
			ret.Add(next.Key);
			node = next.Value;
		}

		result = new string([.. ret]);
		return true;
	}
}
