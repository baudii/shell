namespace codecraftersshell.src.AutoCompletion;

public class TrieNode
{
	public Dictionary<char, TrieNode> Next { get; } = [];

	public bool IsTerminal { get; set; } = false;
}
