namespace codecraftersshell.src.AutoCompletion;

public class TrieNode
{
	public Dictionary<char, TrieNode> Next { get; } = [];

	public string? TerminalString { get; set; }
}
