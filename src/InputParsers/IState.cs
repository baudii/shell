namespace codecraftersshell.src.InputParsers;

public interface IState
{
	IState HandleChar(char c);
}
