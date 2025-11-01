using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DASTRU_FINAL_PROJECT___Dante_Trinidad_Crospe_Diaz
{
    internal class UI_Texts
    {
        public static void Welcome(string[] welcome)//Big Welcome Text
        {
            foreach (string Welcome in welcome)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(Welcome);
                Thread.Sleep(90);
            }
        }

        public static void Pui(string[] PUI) // POS SYSTEM Text
        {
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (var line in PUI)
            {
                Console.WriteLine(line);
            }
        }

        public static void PleaseLogIn(string[] PUI) //"Please Log In to Continue"
        {
            for (int pli = 0; pli < PUI.Length; pli++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(PUI[pli]);

            }
        }

        
    }
}
