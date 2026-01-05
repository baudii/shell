namespace codecraftersshell.src.inputparser;

public abstract class InputParseState
{
	public abstract InputParseState HandleChar(char c);
}
