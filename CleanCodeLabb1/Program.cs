namespace CleanCodeLabb1;

class Program
{
	public static void Main(string[] args)
	{
		IUserInterface ui = new ConsoleUi();
		IFileManager fileManager = new TextFileManager("result.txt");
		GameController controller = new GameController(ui, fileManager);
		controller.Run();
	}
	
	public class GameController
	{
		private string _correctGuess = "BBBB,";
		public Game Game { get; set; }
		public IUserInterface Ui { get; set; }
		public IFileManager FileManager { get; set; }
		public Player Player { get; set; }

		public GameController(IUserInterface ui, IFileManager fileManager)
		{
			Ui = ui;
			FileManager = fileManager;
		}

		public void Run()
		{
			Player = SetPlayer();
			Game = new Game();
			
			while (Game.IsActive)
			{
				Ui.WriteLine("New game:\n");
				Game.SetNumberToGuess();
				//comment out or remove next line to play real games!
				Ui.WriteLine("For practice, number is: " + Game.NumberToGuess + "\n");
				string result;
				do
				{
					Player.Guess(Ui.GetInputString());
					Ui.WriteLine(Player.CurrentGuess + "\n");
					result = Game.GetResult(Player.CurrentGuess);
					Ui.WriteLine(result + "\n");
				} while (result != _correctGuess);
				FileManager.WriteResult(Player);
				ShowLeaderBoard();
				AskPlayAgain();
			}
		}

		public void AskPlayAgain()
		{
			Ui.WriteLine("Correct, it took " + Player.NumberOfGuesses + " guesses\nContinue?");
			string answer = Ui.GetInputString();
			if (answer != null && answer != "" && answer.Substring(0, 1) == "n")
			{
				Game.IsActive = false;
			}
		}

		public Player SetPlayer()
		{
			Ui.WriteLine("Enter your user name:\n");
			return new Player(Ui.GetInputString());
		}

		public void ShowLeaderBoard()
		{
			var leaderBoard = new LeaderBoard(FileManager.ReadResults());
			foreach (var line in leaderBoard.Get())
			{
				Ui.WriteLine(line);
			}
		}
	}

	public interface IUserInterface
	{
		public string GetInputString();
		public void WriteLine(string message);
		public double GetInputNumber();
	}

	public class ConsoleUi : IUserInterface
	{
		public string GetInputString() => Console.ReadLine() ?? "";
		public void WriteLine(string message) => Console.WriteLine(message);
		public double GetInputNumber()
		{
			double number;
			while (true)
			{
				string input = GetInputString();
				if (double.TryParse(input, out number))
				{
					return number;
				}
				WriteLine("Invalid input. Enter a valid number.");
			}
		}
	}

	public class Game
	{
		public bool IsActive { get; set; }
		public string NumberToGuess { get; private set; }

		public Game()
		{
			IsActive = true;
		}
		public void SetNumberToGuess()
		{
			Random randomNumberGenerator = new Random();
			string numberToGuess = "";
			for (int i = 0; i < 4; i++)
			{
				string randomNumber = Convert.ToString(randomNumberGenerator.Next(10));
				while (numberToGuess.Contains(randomNumber))
				{
					randomNumber = Convert.ToString(randomNumberGenerator.Next(10));
				}
				numberToGuess += randomNumber;
			}

			NumberToGuess = numberToGuess;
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
	}

	public class LeaderBoard
	{
		public List<PlayerData> Results { get; set; }
		public LeaderBoard(List<PlayerData> results)
		{
			Results = results;
		}
		public List<String> Get()
		{
			var leaderBoard = new List<String>();
			Results.Sort((p1, p2) => p1.Average().CompareTo(p2.Average()));
			leaderBoard.Add("Player   games average");
			foreach (PlayerData player in Results)
			{
				leaderBoard.Add(string.Format("{0,-9}{1,5:D}{2,9:F2}", player.Name, player.TotalGames, player.Average()));
			}

			return leaderBoard;
		}
	}
}

public interface IDataStore
{
	public void WriteResult(Player player);
	public List<PlayerData> ReadResults();

}

public class TextFileStore : IDataStore
{
	public string FilePath { get; set; }
	private string _separator = "#&#";

	public TextFileStore(string path)
	{
		FilePath = path;
	}

	public void WriteResult(Player player)
	{
		using (StreamWriter writer = new StreamWriter(FilePath, append: true))
		{
			writer.WriteLine(player.Name + _separator + player.NumberOfGuesses);
		}
	}

	public List<PlayerData> ReadResults()
	{
		var results = new List<PlayerData>();
		if (File.Exists(FilePath))
		{
			using (var reader = new StreamReader(FilePath))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					string[] nameAndGuesses = line.Split(new string[] { _separator }, StringSplitOptions.None);
					string name = nameAndGuesses[0];
					int guesses = int.Parse(nameAndGuesses[1]);
					PlayerData playerData = new PlayerData(name, guesses);
					int position = results.IndexOf(playerData);
					if (position < 0)
					{
						results.Add(playerData);
					}
					else
					{
						results[position].Update(guesses);
					}
				}
			}	
		}
		return results;
	}
}
public class Player
{
	public string Name { get; private set; }
	public string CurrentGuess { get; set; }
	public int NumberOfGuesses { get; set; }

	public Player(string name)
	{
		Name = name;
		NumberOfGuesses = 0;
	}

	public void Guess(string guess)
	{
		CurrentGuess = guess;
		NumberOfGuesses++;
	}
}
public class PlayerData
{
	public string Name { get; private set; }
    public int TotalGames { get; private set; }
	int TotalGuesses;
	
 
	public PlayerData(string name, int guesses)
	{
		this.Name = name;
		TotalGames = 1;
		TotalGuesses = guesses;
	}

	public void Update(int guesses)
	{
		TotalGuesses += guesses;
		TotalGames++;
	}

	public double Average()
	{
		return (double)TotalGuesses / TotalGames;
	}

	
    public override bool Equals(Object p)
	{
		return Name.Equals(((PlayerData)p).Name);
	}

	
    public override int GetHashCode()
    {
		return Name.GetHashCode();
	}
}