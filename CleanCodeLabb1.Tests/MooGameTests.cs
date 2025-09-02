using System.Diagnostics;

namespace CleanCodeLabb1.Tests;

public class MooGameTests
{
    [Theory]
    [InlineData(5, 0)]
    [InlineData(0, 0)]
    public void ResetTotalGuesses_ShouldSetTotalGuessesToZero(int totalGuesses, int expected)
    {
        //Arrange
        var game = new MooGame();
        var player = new MooGamePlayer("Alex");
        player.TotalGuesses = totalGuesses;
        
        //Act
        game.ResetTotalGuesses(player);
        var actual = player.TotalGuesses;
        
        //Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("3", "3")]
    [InlineData("0000", "0000")]
    public void SetNumberToGuess_ShouldSetNumberToGuessToNumber(string number, string expected)
    {
        //Arrange
        var game = new MooGame();
        
        //Act
        game.SetNumberToGuess(number);
        var actual = game.NumberToGuess;
        
        //Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("1234", "1234")]
    [InlineData("00", "00")]
    
    public void CheckGuess_WhenInputValid_ShouldReturnInput(string number, string expected)
    {
        //Arrange
        var fakeUi = new FakeUserInterface(new Queue<string>(new[] { number }));
        var game = new MooGame();
        
        //Act
        var actual = game.CheckGuess(fakeUi);
        
        //Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("12345", "1234", "1234")]
    [InlineData("1122334", "0000", "0000")]
    public void CheckGuess_WhenInputNotValid_ShouldReturnInputAfterFirstTry(string firstTry, string secondTry, string expected)
    {
        //Arrange
        var fakeUi = new FakeUserInterface(new Queue<string>(new[] { firstTry, secondTry }));
        var game = new MooGame();
        
        //Act
        var actual = game.CheckGuess(fakeUi);
        
        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetRandomNumber_ShouldReturnFourCharacters()
    {
        //Arrange
        var game = new MooGame();
        var expected = 4;
        
        //Act
        var actual = game.GetRandomNumber();
        
        //Assert
        Assert.Equal(expected, actual.Length);
    }

    [Fact]
    public void GetRandomNumber_ShouldNotContainDuplicates()
    {
        //Arrange
        var game = new MooGame();
        var expected = 4;
        
        //Act
        var result = game.GetRandomNumber();
        var actual = result.Distinct().Count();
        
        //Assert
        Assert.Equal(expected, actual);
    }
}

public class FakeUserInterface : IUserInterface
{
    private Queue<string> _inputs;
    public List<string> Outputs = new();

    public FakeUserInterface(Queue<string> inputs)
    {
        _inputs = inputs;
    }
    public string GetInputString() => _inputs.Dequeue();
        
    public void WriteLine(string message) => Outputs.Add(message);
}
