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

	public bool TryFindAll(string word, out List<string> result)
	{
		var node = _root;
		for (int i = 0; i < word.Length; i++)
		{
			var ch = char.ToLowerInvariant(word[i]);
			if (!node.Next.TryGetValue(ch, out var next))
			{
				result = [];
				return false;
			}

			node = next;
		}

		result = GetAllStartingFromNode(node);
		return true;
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
