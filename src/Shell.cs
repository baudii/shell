using codecraftersshell.src.AutoCompletion;
using codecraftersshell.src.Commands;
using codecraftersshell.src.InputParsers;
using codecraftersshell.src.Output;
using ReadLine;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Reflection;

namespace codecraftersshell.src;

public class Shell
{
	private readonly Dictionary<string, Func<CommandData, ShellCommand>> _commandFactory;

	private readonly IPathEnvResolver _pathEnvResolver;
	private readonly IWDController _wdController;
	private readonly Func<IRedirectableOutputWriter> _outputWriterFactory;

	private readonly static HashSet<string> _specialCommands = [">", "1>", ">>", "1>>", "2>", "2>>", "|", "|&"];

	private List<string> _history;

	public Shell(
		IPathEnvResolver pathEnvResolver,
		IWDController workingDirectoryController,
		Func<IRedirectableOutputWriter> outputWriterFactory)
	{
		_outputWriterFactory = outputWriterFactory;
		_pathEnvResolver = pathEnvResolver;
		_wdController = workingDirectoryController;
		_history = [];
		_commandFactory = new()
		{
			{ "echo",		(commandData) => new EchoCommand(commandData) },
			{ "type",		(commandData) => new TypeCommand(commandData, this, _pathEnvResolver) },
			{ "exit",		(commandData) => new ExitCommand(commandData) },
			{ "pwd",		(commandData) => new PwdCommand(commandData, _wdController) },
			{ "cd",			(commandData) => new CdCommand(commandData, _wdController) },
			{ "history",	(commandData) => new HistoryCommand(commandData, _history) },
		};
	}

	public async Task Run()
	{
		var allExecutables = _pathEnvResolver.GetAllExecutables();
		string[] commands = [.. _commandFactory.Keys, .. allExecutables];
		ReadLine.ReadLine.Context.HistoryEnabled = true;
		ReadLine.ReadLine.Context.AutoCompletionHandler = new AutoCompletionHandler(commands);
		_history = ReadLine.ReadLine.Context.History;
		LoadHistory(_history);

		List<Task> tasks = [];
		while (true)
		{
			var input = ReadLine.ReadLine.Read(prompt: "$ ");
			var commandDatas = GetCommands(input);
			if (commandDatas.Count == 0)
			{
				continue;
			}

			bool exit = false;
			foreach (var commandData in commandDatas)
			{
				tasks.Add(Task.Run(() =>
				{
					try
					{
						var command = GetShellCommand(commandData);
						if (!command.Execute())
						{
							exit = true;
						}
					}
					catch (Exception ex)
					{
						var bashOutput = _outputWriterFactory.Invoke();
						bashOutput.WriteLine($"-bash: runtime: {ex.Message}", OutputType.Error);
					}
				}));
			}

			await Task.WhenAll(tasks);
			tasks.Clear();
			commandDatas.ForEach(x => x.Dispose());
			if (exit)
			{
				break;
			}
		}

		SaveHistory(_history);
	}

	public bool IsCommandBuiltIn(string command)
	{
		return _commandFactory.ContainsKey(command);
	}

	public List<CommandData> ParseInput(string input, Func<string?> inputReader)
	{
		var result = new List<CommandData>();
		var commandWords = InputParser.ParseRawInput(input);
		var start = 0;
		var end = GetCommandEnd(commandWords, start);
		Pipe? pipe = null;

		while (start < end)
		{
			var command = commandWords[start];
			var args = commandWords[(start + 1)..end].ToArray();
			var commandData = new CommandData(command, args, _outputWriterFactory, pipe);
			pipe = null;

			result.Add(commandData);

			if (end == commandWords.Count)
			{
				break;
			}

			if (end + 1 >= commandWords.Count)
			{
				do
				{
					input = inputReader()!;
				}
				while (string.IsNullOrWhiteSpace(input));

				var nextCommandWords = InputParser.ParseRawInput(input);
				commandWords.AddRange(nextCommandWords);
			}

			HandleSpecialCommand(commandWords, commandData, ref end, ref pipe);
			start = end + 1;
			end = GetCommandEnd(commandWords, start);
		}

		if (end < commandWords.Count)
		{
			throw new InvalidOperationException($"{commandWords[end]}: not found");
		}

		return result;
	}

	private List<CommandData> GetCommands(string? input)
	{
		List<CommandData> commandDatas = [];
		// Console.Write(Environment.CurrentDirectory
		if (string.IsNullOrWhiteSpace(input))
		{
			return commandDatas;
		}

		try
		{
			commandDatas = ParseInput(input, () => ReadLine.ReadLine.Read(prompt: "> "));
		}
		catch (Exception ex)
		{
			var bashOutput = _outputWriterFactory.Invoke();
			bashOutput.WriteLine($"-bash: {ex.Message}", OutputType.Error);
		}

		return commandDatas;
	}

	private static void SaveHistory(List<string> history)
	{
		var path = Environment.GetEnvironmentVariable("HISTFILE");
		if (!File.Exists(path))
		{
			return;
		}

		File.WriteAllLines(path, history);
	}

	private static void LoadHistory(List<string> list)
	{
		var path = Environment.GetEnvironmentVariable("HISTFILE");
		if (!File.Exists(path))
		{
			return;
		}

		var lines = File.ReadAllLines(path);
		list.AddRange(lines);
	}

	private static void HandleSpecialCommand(List<string> commandWords, CommandData commandData, ref int end, ref Pipe? pipe)
	{
		var specialCommand = commandWords[end];
		if (specialCommand is ">" or "1>" or ">>" or "1>>" or "2>" or "2>>")
		{
			var redirectType = specialCommand.EndsWith(">>", StringComparison.Ordinal) ? RedirectType.Append : RedirectType.Overwrite;
			var outputType = specialCommand.StartsWith('2') ? OutputType.Error : OutputType.Output;
			var destination = commandWords[++end];
			commandData.Writer.RedirectToFile(destination, outputType, redirectType);
		}
		else if (specialCommand is "|" or "|&")
		{
			var outputType = specialCommand is "|&" ? OutputType.Error : OutputType.Output;
			var nextPipe = new Pipe();
			var stream = nextPipe.Writer.AsStream(leaveOpen: true);
			commandData.Writer.RedirectToStream(stream, outputType);
			commandData.Writer.OnComplete = () => nextPipe.Writer.Complete();
			pipe = nextPipe;
		}
		else
		{
			throw new ArgumentException($"Special command {specialCommand} is not supported");
		}
	}

	private static int GetCommandEnd(List<string> commandWords, int start)
	{
		int end = commandWords.Count;
		for (int i = start; i < commandWords.Count; i++)
		{
			var word = commandWords[i];
			if (_specialCommands.Contains(word))
			{
				end = i;
				break;
			}
		}

		return end;
	}

	private ShellCommand GetShellCommand(CommandData commandData)
	{
		if (_commandFactory.TryGetValue(commandData.Command, out var shellCommandFactory))
		{
			return shellCommandFactory.Invoke(commandData);
		}

		var executablePath = _pathEnvResolver.ResolveCommand(commandData.Command);
		if (!string.IsNullOrWhiteSpace(executablePath))
		{
			return new PathBinaryCommand(commandData, _wdController, executablePath);
		}

		return new CommandNotFound(commandData);
	}
}
