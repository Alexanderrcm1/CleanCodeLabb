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
        
        Assert.Equal(expected, actual);
    }
}