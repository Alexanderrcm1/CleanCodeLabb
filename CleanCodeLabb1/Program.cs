namespace CleanCodeLabb1;

class Program
{
	public static void Main(string[] args)
	{

		Game game = new Game();
		IUserInterface ui = new ConsoleUi();
		ui.WriteLine("Enter your user name:\n");
		Player player = new Player(ui.GetInputString());
		PlayerController playerController = new PlayerController(player);

		while (game.IsActive)
		{
			ui.WriteLine("New game:\n");
			//comment out or remove next line to play real games!
			ui.WriteLine("For practice, number is: " + game.NumberToGuess + "\n");
			playerController.Guess(ui.GetInputString());
			
			playerController.IncrementNumberOfGuesses();
			string result = game.GetResult(game.NumberToGuess, player.CurrentGuess);
			Console.WriteLine(result + "\n");
			while (result != "BBBB,")
			{
				playerController.IncrementNumberOfGuesses();
				playerController.Guess(ui.GetInputString());
				ui.WriteLine(player.CurrentGuess + "\n");
				result = game.GetResult(game.NumberToGuess, player.CurrentGuess);
				ui.WriteLine(result + "\n");
			}
			StreamWriter output = new StreamWriter("result.txt", append: true);
			output.WriteLine(player.Name + "#&#" + player.NumberOfGuesses);
			output.Close();
			showTopList();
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
	static void showTopList()
	{
		StreamReader input = new StreamReader("result.txt");
		List<PlayerData> results = new List<PlayerData>();
		string line;
		while ((line = input.ReadLine()) != null)
		{
			string[] nameAndScore = line.Split(new string[] { "#&#" }, StringSplitOptions.None);
			string name = nameAndScore[0];
			int guesses = Convert.ToInt32(nameAndScore[1]);
			PlayerData pd = new PlayerData(name, guesses);
			int pos = results.IndexOf(pd);
			if (pos < 0)
			{
				results.Add(pd);
			}
			else
			{
				results[pos].Update(guesses);
			}
			
			
		}
		results.Sort((p1, p2) => p1.Average().CompareTo(p2.Average()));
		Console.WriteLine("Player   games average");
		foreach (PlayerData p in results)
		{
			Console.WriteLine(string.Format("{0,-9}{1,5:D}{2,9:F2}", p.Name, p.NGames, p.Average()));
		}
		input.Close();
	}
}
public class Player
{
	public string Name { get; private set; }
	public string CurrentGuess { get; set; }
	public int NumberOfGuesses { get; set; }
	public int TotalGuesses { get; set; }
	public int TotalGames { get; set; }

	public Player(string name)
	{
		Name = name;
		NumberOfGuesses = 0;
	}
	public void IncrementNumberOfGuesses()
	{
		NumberOfGuesses++;
	}

	public void UpdateTotalGamesAndGuesses()
	{
		TotalGuesses += NumberOfGuesses;
		TotalGames++;
	}
}

public class PlayerController
{
	public Player Player { get; private set; }
	public PlayerController(Player player)
	{
		Player = player;
	}
	public void Guess(string guess)
	{
		Player.CurrentGuess = guess;
	}

	public void IncrementNumberOfGuesses()
	{
		Player.NumberOfGuesses++;
	}

	public void UpdateTotalGuesses(int guesses)
	{
		Player.TotalGuesses += guesses;
	}
}
public class PlayerData
{
	public string Name { get; private set; }
    public int NGames { get; private set; }
	int totalGuess;
	
 
	public PlayerData(string name, int guesses)
	{
		this.Name = name;
		NGames = 1;
		totalGuess = guesses;
	}

	public void Update(int guesses)
	{
		totalGuess += guesses;
		NGames++;
	}

	public double Average()
	{
		return (double)totalGuess / NGames;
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