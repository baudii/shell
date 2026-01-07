namespace codecraftersshell.src.AutoCompletion;

public class Trie
{
	private readonly TrieNode _root = new();

	public void Insert(string word)
	{
		var node = _root;
		for (int i = 0; i < word.Length; i++)
		{
			var ch = word[i];
			if (!node.Next.TryGetValue(ch, out var next))
			{
				next = new TrieNode();
				node.Next[ch] = next;
			}

			node = next;
		}

		node.TerminalString = word;
	}

	public bool TryAutoComplete(string prefix, out string result)
	{
		var node = TraverseUpToPrefix(prefix);
		if (node is null)
		{
			result = string.Empty;
			return false;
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
		if (node.Next.Count == 0)
		{
			result += " ";
		}

		return true;
	}

	public bool TryFindAllAutoCompletions(string word, out List<string> result)
	{
		var node = TraverseUpToPrefix(word);
		if (node is null)
		{
			result = [];
			return false;
		}

		result = GetAllStartingFromNode(node);
		return true;
	}

	private TrieNode? TraverseUpToPrefix(string prefix)
	{
		var node = _root;
		for (int i = 0; i < prefix.Length; i++)
		{
			var ch = prefix[i];
			if (!node.Next.TryGetValue(ch, out var next))
			{
				return null;
			}

			node = next;
		}

		return node;
	}

	private static List<string> GetAllStartingFromNode(TrieNode node)
	{
		var res = new List<string>();
		var q = new Queue<TrieNode>();
		q.Enqueue(node);
		while (q.Count > 0)
		{
			node = q.Dequeue();
			if (node.TerminalString is not null)
			{
				res.Add(node.TerminalString);
				continue;
			}

			foreach (var next in node.Next.Values)
			{
				q.Enqueue(next);
			}
		}

		return res;
	}
}
