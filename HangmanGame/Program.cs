using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        int attempts = 5;
        
        bool win = false;
        List<string> words = new List<string> { "programming", "table", "imagination", "sandwich", "tiger" };

        Random random = new Random();
        int num = random.Next(0, words.Count);

        List<char> guessedLetters = new List<char>();

        while (attempts > 0 && !win)
        {   
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===================== HangMan =====================");
            Console.ResetColor();
            
            foreach (char w in words[num])
            {
                if (guessedLetters.Contains(w))
                {
                    Console.Write(w + " ");
                }

                else
                {
                    Console.Write("_ ");
                }
                    
            }

            Console.WriteLine($"Attempt: {attempts}");
            Console.Write("Guess a letter: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            char guess = Convert.ToChar(Console.ReadLine().ToLower());

            if (words[num].Contains(guess))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Correct!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Incorrect!");
                Console.ResetColor();
                attempts--;

            }

            guessedLetters.Add(guess);

            bool wordComplete = true;
            foreach (char w in words[num])
            {
                if (!guessedLetters.Contains(w))
                {
                    wordComplete = false;
                }
                    
            }

            win = wordComplete;
            Console.ReadKey();
        }

        
        if (win)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("you win!!");
            Console.ResetColor();
            
        }

        else
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($" Game over!! The word was {words[num]}"); 
            Console.ResetColor();
        }
            
    }
}
