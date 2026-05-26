using Xunit;

public class TicTacToeTests
{
    // Тест 1: Проверяем, что три "X" в верхнем ряду дают победу
    [Fact]
    public void CheckWinner_ThreeXInRow_ReturnsTrue()
    {
        string[] board = { "X", "X", "X", "4", "5", "6", "7", "8", "9" };

        bool result = Game.CheckWinner(board);

        Assert.True(result);
    }

    // Тест 2: Проверяем, что пустая доска НЕ дает победу
    [Fact]
    public void CheckWinner_EmptyBoard_ReturnsFalse()
    {
        string[] board = { "1", "2", "3", "4", "5", "6", "7", "8", "9" };

        bool result = Game.CheckWinner(board);

        Assert.False(result);
    }

    // Тест 3: Проверяем, что если все клетки заняты без линий — это ничья
    [Fact]
    public void CheckDraw_FullBoardNoWinner_ReturnsTrue()
    {
        string[] board = { "X", "O", "X", 
                           "X", "O", "O", 
                           "O", "X", "X" };

        bool result = Game.CheckDraw(board);

        Assert.True(result);
    }
}
