using System;

public class Game
{
    static void Main(string[] args)
    {
        string[] board = {"1","2","3","4","5","6","7","8","9"};
        string currentPlayer = "X";

        while (true)
        {
            Console.Clear();
            Console.WriteLine(" X/0 GAME");
            Console.WriteLine("--------------------");

            Console.WriteLine("     |     |     ");
            Console.WriteLine($"  {board[0]}  |  {board[1]}  |  {board[2]}  ");
            Console.WriteLine("_____|_____|_____");
            Console.WriteLine("     |     |     ");
            Console.WriteLine($"  {board[3]}  |  {board[4]}  |  {board[5]}  ");
            Console.WriteLine("_____|_____|_____");
            Console.WriteLine("     |     |     ");
            Console.WriteLine($"  {board[6]}  |  {board[7]}  |  {board[8]}  ");
            Console.WriteLine("     |     |     ");
            Console.WriteLine("--------------------");


            if (CheckWinner(board))
            {
                string winner = (currentPlayer == "X") ? "O" : "X";
                Console.WriteLine($"Поздравляем! Игрок {winner} победил!");
                break;
            }

            if (CheckDraw(board))
            {
                Console.WriteLine("Ничья! Свободных клеток больше нет.");
                break;
            }

            Console.Write($"Игрок {currentPlayer}, выберите свободную клетку (1-9): ");
            string choice = Console.ReadLine();

            if (int.TryParse(choice, out int cellNumber) && cellNumber >= 1 && cellNumber <= 9)
            {
                int index = cellNumber - 1;

                if (board[index] != "X" && board[index] != "O")
                {
                    board[index] = currentPlayer;

                    if (currentPlayer == "X")
                    {
                        currentPlayer = "O";
                    }
                    else
                    {
                        currentPlayer = "X";
                    }
                    
                }
                
            }
        
        }

    }

     public static bool CheckWinner(string[] b)
        {
            int[][] winLines = new int[][]
            {
                new[] {0, 1, 2}, new[] {3, 4, 5}, new[] {6, 7, 8}, // Горизонтали
                new[] {0, 3, 6}, new[] {1, 4, 7}, new[] {2, 5, 8}, // Вертикали
                new[] {0, 4, 8}, new[] {2, 4, 6}   
                
            };

            foreach (var line in winLines)
            {
                if (b[line[0]] == b[line[1]] && b[line[1]] == b[line[2]])
                {
                    return true;
                }
            
            }
            return false;
        
        }

    public static bool CheckDraw(string[] b)
    {
        foreach (string cell in b)
        {
            if (cell != "X" && cell != "O")
            {
                return false;
            }
        }
        
        return true;
            
    }
    
}