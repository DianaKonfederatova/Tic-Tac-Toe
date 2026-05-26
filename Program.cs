using System;

class Game
{
    static void Main(string[] args)
    {
        string[] board = {"1","2","3","4","5","6","7","8","9"};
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
    }
    
}