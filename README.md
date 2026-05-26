# Tic Tac Toe Game
A  implementation of the Tic-Tac-Toe game in C#, built as a demonstration of clean code, automated testing, and professional Git workflow practices.
### Game Rules
* **Players:** The game requires two players taking turns.
* **Board:** Played on a 3x3 squares grid.
* **Symbols:** One player marks crosses (X), the other marks noughts (O).
* **Winning Condition:** The first player to align three of their symbols in a row (horizontally, vertically, or diagonally) wins the game.
* **Strategy:** Players can block the opponent's rows to prevent them from winning.

### Tech Stack
* **Language:** C#
* **Platform:** .NET 10.0 (Console Application)
* **Testing Framework:** xUnit

## How to Run the Game
To build and launch the console application, navigate to the root directory and run:
```bash
dotnet run
```

## How to Test
The project includes automated unit tests covering the core game logic (win and draw validations). To run the test suite, use the following command:
```bash
dotnet test TicTacToe.Tests/TicTacToe.Tests.csproj
```

