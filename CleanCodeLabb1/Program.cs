namespace CleanCodeLabb1;

class Program
{
	public static void Main(string[] args)
	{
		IUserInterface ui = new ConsoleUi();
		IDataStore dataStore = new TextFileStore("result.txt");
		IGame game = new MooGame();
		ui.WriteLine("Enter your name: ");
		IPlayer player = new MooGamePlayer(ui.GetInputString());
		GameController controller = new GameController(game, player, ui, dataStore);	
		controller.Run();
		ILeaderBoard leaderBoard = new MooGameLeaderboard(dataStore.Read());
		controller.ShowLeaderBoard(leaderBoard);
	}
}
public class GameController
	{
		public IGame Game { get; set; }
		public IPlayer Player { get; set; }
		public IUserInterface Ui { get; set; }
		public IDataStore DataStore { get; set; }

		public GameController(IGame game, IPlayer player, IUserInterface ui, IDataStore dataStore)
		{
			Game = game;
			Ui = ui;
			DataStore = dataStore;
			Player = player;
		}

		public void Run()
		{
			Game.Start(Player, Ui, DataStore);
		}

		public void ShowLeaderBoard(ILeaderBoard leaderBoard)
		{
			var board = leaderBoard.GetLeaderboard();
			foreach (var player in board)
			{
				Ui.WriteLine(player);
			}
			
		}
	}

public interface IUserInterface
	{
		public string GetInputString();
		public void WriteLine(string message);
	}

public class ConsoleUi : IUserInterface
	{
		public string GetInputString() => Console.ReadLine() ?? "";
		public void WriteLine(string message) => Console.WriteLine(message);
	}

public interface IGame
{
	public string Name { get; set; }
	public bool IsActive { get; set; }
	public void Start(IPlayer player, IUserInterface ui, IDataStore dataStore);
	public void End();
	public void AskPlayAgain(IUserInterface ui, IPlayer player);


}

public class MooGame : IGame
{
	public string Name { get; set; } = "Moo Game";
	private const string CorrectResult = "BBBB,";
	private const int MaxCharacters = 4;
	public bool IsActive { get; set; }
	public string NumberToGuess { get; set; }

	public MooGame()
	{
		IsActive = true;
	}

	public void Start(IPlayer player, IUserInterface ui, IDataStore dataStore)
	{
		var mooPlayer = (MooGamePlayer)player;
		while (IsActive)
		{
			PlayRound(mooPlayer, ui, dataStore);
			AskPlayAgain(ui, player);
		}
	}

	public void PlayRound(MooGamePlayer player, IUserInterface ui, IDataStore dataStore)
	{
		string randomNumber = GetRandomNumber();
		SetNumberToGuess(randomNumber);
		
		ui.WriteLine("New game:\n");
		//comment out or remove next line to play real games!
		ui.WriteLine("For practice, number is: " + NumberToGuess + "\n");
		string result;
		do
		{
			string guess = CheckGuess(ui);
			player.Guess(guess);
			
			ui.WriteLine(player.CurrentGuess + "\n");
			result = GetResult(player.CurrentGuess);
			ui.WriteLine(result + "\n");
		} while (result != CorrectResult);
		ui.WriteLine("Correct, it took " + player.TotalGuesses + " guesses");
		dataStore.Save(player);
	}

	public string CheckGuess(IUserInterface ui)
	{
		string input;
		do
		{
			input = ui.GetInputString();
			if (input.Length > MaxCharacters)
			{
				ui.WriteLine("Max characters in guess is 4. Try Again");
			}
		} while (input.Length > MaxCharacters);

		return input;
	}
	
	public void AskPlayAgain(IUserInterface ui, IPlayer player)
	{
		while (true)
		{
			ui.WriteLine($" Play Again? (Y/N):");
			string answer = ui.GetInputString().Trim().ToLower();
			if (answer == "y" || answer == "yes")
			{
				ResetTotalGuesses(player);
				return;
			}
			if (answer == "n" || answer == "no")
			{
				End();
				return;
			}
			ui.WriteLine("Invalid input. Try again.");
		}
	}

	public void End()
	{
		IsActive = false;
	}

	public void SetNumberToGuess(string number)
	{
		NumberToGuess = number;
	}

	public string GetRandomNumber()
	{
		Random randomNumberGenerator = new Random();
		string numberToGuess = "";
		string randomNumber;
		for (int i = 0; i < 4; i++)
		{
			do
			{
				randomNumber = Convert.ToString(randomNumberGenerator.Next(10));
			} while (numberToGuess.Contains(randomNumber));
			numberToGuess += randomNumber;
			
		}
		return numberToGuess;
	}
	
	public string GetResult(string playerGuess)
	{
		int cows = 0, bulls = 0;
		playerGuess += "    ";     // if player entered less than 4 chars
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				if (NumberToGuess[i] == playerGuess[j])
				{
					if (i == j)
					{
						bulls++;
					}
					else
					{
						cows++;
					}
				}
			}
		}
		return "BBBB".Substring(0, bulls) + "," + "CCCC".Substring(0, cows);
	}

	public void ResetTotalGuesses(IPlayer player)
	{
		player.TotalGuesses = 0;
	}
	
}

public interface ILeaderBoard
{
	public List<String> GetLeaderboard();
}

public class MooGameLeaderboard : ILeaderBoard
{
	public List<string> Stats { get; set; }
	public const string _separator = "#&#";

	public MooGameLeaderboard(List<string> stats)
	{
		Stats = stats;
	}
	public List<String> GetLeaderboard()
	{
		var players = BuildPlayersFromStats();
		SortPlayersByAverageGuesses(players);
		return BuildLeaderboard(players);
	}

	public List<MooGamePlayer> BuildPlayersFromStats()
	{
		var players = new List<MooGamePlayer>();

		foreach (var stat in Stats)
		{
			string[] nameAndGuess = stat.Split(_separator);
			string name = nameAndGuess[0];
			int guesses = int.Parse(nameAndGuess[1]);
			
			var existing = players.FirstOrDefault(p => p.Name == name);
			if (existing == null)
			{
				players.Add(new MooGamePlayer(name) {TotalGuesses = guesses, TotalGames = 1});
			}
			else
			{
				existing.UpdateStats(guesses);
			}
		}

		return players;
	}

	public void SortPlayersByAverageGuesses(List<MooGamePlayer> players)
	{
		players.Sort((p1, p2) => p1.AverageGuesses().CompareTo(p2.AverageGuesses()));
	}

	public List<String> BuildLeaderboard(List<MooGamePlayer> players)
	{
		var leaderBoard = new List<string>();
		leaderBoard.Add($"{ "Player",-9}{ "Games",5}{ "Average",9}");
		foreach (var player in players)
		{
			leaderBoard.Add($"{player.Name,-9}{player.TotalGames,5}{player.AverageGuesses(),9:F2}");
		}

		return leaderBoard;
	}
}

public interface IDataStore
{
	public void Save(IPlayer player);
	public List<String> Read();

}

public class TextFileStore : IDataStore
{
	public string FilePath { get; set; }
	private const string _separator = "#&#";

	public TextFileStore(string path)
	{
		FilePath = path;
	}

	public void Save(IPlayer player)
	{
		using StreamWriter writer = new StreamWriter(FilePath, append: true);
		writer.WriteLine(player.Name + _separator + player.TotalGuesses);
	}

	public List<String> Read()
	{
		var results= new List<String>();
		if (File.Exists(FilePath))
		{
			using (var reader = new StreamReader(FilePath))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					results.Add(line);
				}
			}	
		}
		return results;
	}
}

public interface IPlayer
{
	public string Name { get; set; }
	public int TotalGuesses { get; set; }
}

public class MooGamePlayer : IPlayer
{
	public string Name { get; set; }
	public int TotalGames { get; set; }
	public int TotalGuesses { get; set; }
	public string CurrentGuess { get; set; }

	public MooGamePlayer(string name)
	{
		Name = name;
		TotalGames = 1;
	}

	public void Guess(string guess)
	{
		CurrentGuess = guess;
		TotalGuesses++;
	}
	
	
	public void UpdateStats(int guesses)
	{
		TotalGuesses += guesses;
		TotalGames++;
	}

	public double AverageGuesses()
	{
		return (double)TotalGuesses / TotalGames;
	}
	
	public override bool Equals(Object p)
	{
		return Name.Equals(((MooGamePlayer)p).Name);
	}

	
	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}
}
