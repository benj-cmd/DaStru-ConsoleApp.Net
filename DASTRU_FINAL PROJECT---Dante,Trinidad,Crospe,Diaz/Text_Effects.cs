using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DASTRU_FINAL_PROJECT___Dante_Trinidad_Crospe_Diaz
{
    internal class Text_Effects
    {
        public static void TypeWithDelay(string text, int delay)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine(); // Move to the next line after typing the entire text
        }
       
        public static void PressAnyKey()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine("\t\t\t\t\t\t   Press any key to continue.");
                Thread.Sleep(100);
                Console.SetCursorPosition(0, Console.CursorTop - 1);
                ClearCurrentConsoleLine();
                Thread.Sleep(300);
            }

            Console.WriteLine("\t\t\t\t\t\t   Press any key to continue.");
            Console.ReadKey();
            Console.Clear();
        }

        public static void ClearCurrentConsoleLine()
        {
            int currentLineCursor = Console.CursorTop;
            Console.SetCursorPosition(0, currentLineCursor);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, currentLineCursor);
        }

        public static void PrintWithTypingEffect(string text, int delay)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
        }

        public static void Login(string userType)
        {
            Console.ForegroundColor= ConsoleColor.White;
            Console.WriteLine($"Logging in as {userType}...\n".PadLeft(75));

            // Simulating a delay for the login process
            Thread.Sleep(150);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Welcome, {userType}!".PadLeft(70));
            Console.ReadLine(); // Pause to see the result
            
        }

        public static void Navigation(List<string> menuOptions, int selectedOptionIndex)
        {
            for (int i = 0; i < menuOptions.Count; i++)
            {
                if (i == selectedOptionIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                Console.WriteLine($"\t\t\t\t\t\t  {menuOptions[i]}   ");

                Console.ResetColor();
            }
        }

        public static string GetHiddenConsoleInput()
        {
            string input = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true); // hide the character

                // Check for backspace or delete key and adjust the input accordingly
                if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    Console.Write("\b \b"); // Move the cursor back, write a space, move back again
                    input = input.Substring(0, input.Length - 1);
                }
                else if (key.Key != ConsoleKey.Enter)
                {
                    input += key.KeyChar;
                    Console.Write("*");
                   
                }
               
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine(); // Move to the next line after Enter is pressed
            return input;
        }
    }
}
