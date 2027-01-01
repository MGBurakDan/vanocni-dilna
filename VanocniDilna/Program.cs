using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Veselé Vánoce!");

            Darecky();
        }

        static void Darecky()
        {
            List<string> pytlikDarku = new List<string>();
            string nazevDarecku;
            string kontrola;
            int pocetDarecku = 0;
            do
            {
                nazevDarecku = Console.ReadLine();
                kontrola = nazevDarecku.Trim();
                if (kontrola !="") {pytlikDarku.Add(nazevDarecku); }


            } while (kontrola != "");

            int i = 1;
            foreach (string darek in pytlikDarku)
            {
                Console.Write(i+". "+darek+", ");
                i++;
                pocetDarecku += 1;
            }
            Console.WriteLine("");
            Console.WriteLine("pocet darku: "+pocetDarecku);
            Console.WriteLine("");
            Console.WriteLine("stiskni enter pro ukonceni");

            while (true)
            {
                ConsoleKeyInfo input = Console.ReadKey();
                if (input.Key == ConsoleKey.Enter) { return; }
            } 

        }
    }
}
