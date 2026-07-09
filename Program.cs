using System;
using System.IO;

class Program

{

static void Main(string[] args)
{
    Console.WriteLine("Welcome to the Maze Game! Use the arrow keys to navigate through the maze. You will be chased by bad guys, so be sure to avoid them and make it to the exit! Bonus: If you collect all 10 coins the gate to the treasure room will open! Good Luck! Press any key to begin...");
    
    Console.ReadKey(true);

    string[] mapRows = File.ReadAllLines("maze.txt");

    int badGuy1Row = 5;
    int badGuy1Col = 14;

    int badGuy2Row = 15;
    int badGuy2Col = 38;

    mapRows[badGuy1Row] = ReplaceChar(mapRows[badGuy1Row], badGuy1Col, ' ');
    mapRows[badGuy2Row] = ReplaceChar(mapRows[badGuy2Row], badGuy2Col, ' ');

    Console.Clear();

    foreach (string row in mapRows)
    {
        Console.WriteLine(row);
    }

        ConsoleKey key;

    int score = 0;
    DateTime startTime = DateTime.Now;

    int playerRow = 1;
    int playerCol = 1;

     Console.SetCursorPosition(playerCol, playerRow);

   

    int badGuy1Direction = 1;
    int badGuy2Direction = -1;



do
    {
        key = Console.ReadKey(true).Key;

         int newTop = playerRow;
         int newLeft = playerCol;

           if (key == ConsoleKey.Escape)
               return;

            if (key == ConsoleKey.UpArrow) newTop--;
          if (key == ConsoleKey.DownArrow) newTop++;
          if (key == ConsoleKey.LeftArrow) newLeft--;
          if (key == ConsoleKey.RightArrow) newLeft++;

          TryMove(newTop, newLeft, mapRows);

          if(Console.CursorTop == newTop && Console.CursorLeft == newLeft)
            {
                playerRow = newTop;
                playerCol = newLeft;

                if (mapRows[newTop][newLeft] == '^')
                {
                    score += 100;
                    mapRows[newTop] = mapRows[newTop].Remove(newLeft, 1).Insert(newLeft, " ");

                }

                if (mapRows[newTop][newLeft] == '$')
                {
                    score += 200;
                    mapRows[newTop] = mapRows[newTop].Remove(newLeft, 1).Insert(newLeft, " ");

                }
        
          if (score >= 1000)
            {
                 mapRows[9] = ReplaceChar(mapRows[9], 18, ' ');
                 mapRows[10] = ReplaceChar(mapRows[10], 18, ' ');
                 mapRows[11] = ReplaceChar(mapRows[11], 18, ' ');

            }

        int newBadGuy1Row = badGuy1Row + badGuy1Direction;
        int newBadGuy2Row = badGuy2Row + badGuy2Direction;

        if (mapRows[newBadGuy1Row][badGuy1Col] == '*' || mapRows[newBadGuy1Row][badGuy1Col] == '|')
        {
            badGuy1Direction *= -1;
        }
        else
        {
            badGuy1Row = newBadGuy1Row;
        }


        if (mapRows[newBadGuy2Row][badGuy2Col] == '*' || mapRows[newBadGuy2Row][badGuy2Col] == '|')
        {
            badGuy2Direction *= -1;
        }
        else
        {
            badGuy2Row = newBadGuy2Row;
        }

            if ((playerRow == badGuy1Row && playerCol == badGuy1Col) || (playerRow == badGuy2Row && playerCol == badGuy2Col))
            {
                Console.Clear();

                Console.WriteLine("YOU LOSE!");
                Console.WriteLine("The bad guys caught you!");

                Console.WriteLine("Score: " + score);

                return;
            }

          if (mapRows[newTop][newLeft] == '#')
            {
                    Console.Clear();
                    Console.WriteLine("Congratulations! You have reached the exit and won the game!");
                    Console.WriteLine($"Your final score is: {score}");
                    TimeSpan elapsedTime = DateTime.Now - startTime;
                    Console.WriteLine($"Time taken: {elapsedTime} seconds");
                    return;
            }
            
            Console.Clear();

                foreach (string row in mapRows)
            
                {
                    Console.WriteLine(row);
                }

                Console.SetCursorPosition(badGuy1Col, badGuy1Row);
                Console.Write('%');

                Console.SetCursorPosition(badGuy2Col, badGuy2Row);
                Console.Write('%');


                Console.SetCursorPosition(playerCol, playerRow);

                Console.SetCursorPosition(0, mapRows.Length + 1);
                Console.Write("Score: " + score + "     ");
                Console.SetCursorPosition(playerCol, playerRow);
            }
          
          
    } while(true);
}



  static void TryMove(int newTop, int newLeft, string[] mapRows)
{
    
      if (newTop < 0)
        return;

    if (newTop >= mapRows.Length)
        return;

    if (newLeft < 0)
        return;

    if (newLeft >= mapRows[newTop].Length)
        return;

     if (mapRows[newTop][newLeft] == '*' || mapRows[newTop][newLeft] == '|') return;

    Console.SetCursorPosition(newLeft, newTop);
    return;
}

static string ReplaceChar(string text, int index, char newChar)
{
    char[] chars = text.ToCharArray();
    chars[index] = newChar;
    return new string(chars);
}
}
