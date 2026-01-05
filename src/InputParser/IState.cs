namespace codecraftersshell.src.InputParser;

public interface IState
{
	IState HandleChar(char c);
}
