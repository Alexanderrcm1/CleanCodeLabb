namespace CleanCodeLabb1;

class Program
{
	public static void Main(string[] args)
	{

		Game game = new Game();
		IUserInterface ui = new ConsoleUi();
		ui.WriteLine("Enter your user name:\n");
		Player player = new Player(ui.GetInputString());

		while (game.IsActive)
		{
			ui.WriteLine("New game:\n");
			//comment out or remove next line to play real games!
			ui.WriteLine("For practice, number is: " + game.NumberToGuess + "\n");
			player.Guess(ui.GetInputString());
			
			string result = game.GetResult(game.NumberToGuess, player.CurrentGuess);
			Console.WriteLine(result + "\n");
			while (result != "BBBB,")
			{
				player.Guess(ui.GetInputString());
				ui.WriteLine(player.CurrentGuess + "\n");
				result = game.GetResult(game.NumberToGuess, player.CurrentGuess);
				ui.WriteLine(result + "\n");
			}
			FileManager fileManager = new FileManager("result.txt");
			fileManager.WriteResult(player);
			var leaderBoard = new LeaderBoard(fileManager.ReadResults(), ui);
			leaderBoard.Show();
			Console.WriteLine("Correct, it took " + player.NumberOfGuesses + " guesses\nContinue?");
			
			string answer = Console.ReadLine();
			if (answer != null && answer != "" && answer.Substring(0, 1) == "n")
			{
				game.IsActive = false;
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
			NumberToGuess = GetNumberToGuess();
		}
		public string GetNumberToGuess()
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
			return numberToGuess;
		}
		
		public string GetResult(string numberToGuess, string playerGuess)
		{
			int cows = 0, bulls = 0;
			playerGuess += "    ";     // if player entered less than 4 chars
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					if (numberToGuess[i] == playerGuess[j])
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
		public IUserInterface Ui { get; set; }
		public LeaderBoard(List<PlayerData> results, IUserInterface ui)
		{
			Results = results;
			Ui = ui;
		}
		public void Show()
		{
			Results.Sort((p1, p2) => p1.Average().CompareTo(p2.Average()));
			Ui.WriteLine("Player   games average");
			foreach (PlayerData player in Results)
			{
				Console.WriteLine(string.Format("{0,-9}{1,5:D}{2,9:F2}", player.Name, player.TotalGames, player.Average()));
			}
		}
	}
}

public class FileManager
{
	public string FilePath { get; set; }

	public FileManager(string path)
	{
		FilePath = path;
	}

	public void WriteResult(Player player)
	{
		using (StreamWriter writer = new StreamWriter(FilePath, append: true))
		{
			writer.WriteLine(player.Name + "#&#" + player.NumberOfGuesses);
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
					string[] nameAndGuesses = line.Split(new string[] { "#&#" }, StringSplitOptions.None);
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