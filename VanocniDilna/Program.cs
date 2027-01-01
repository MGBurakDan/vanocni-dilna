using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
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

            //Darecky();
            VypisStromek(9);

        }

        static void Darecky()
        {
            List<Darek> pytlikDarku = new List<Darek>();
            string nazevDarecku;
            string kontrola;
            double cenaDarku;
            double celkovaCena = 0;
            int pocetDarecku = 0;
            do
            {
                Console.WriteLine("napis nazev darku");
                nazevDarecku = Console.ReadLine();
                kontrola = nazevDarecku.Trim();
                if (kontrola == "") { break; }
                Console.WriteLine("napis cenu darku");
                cenaDarku = Convert.ToDouble(Console.ReadLine());

                pytlikDarku.Add(new Darek(nazevDarecku, cenaDarku));


            } while (kontrola != "");

            int i = 1;
            foreach (Darek darek in pytlikDarku)
            {
                Console.Write(i + ". " + darek.Nazev + "cena: " + darek.Cena + ", ");
                i++;
                pocetDarecku += 1;
                celkovaCena += darek.Cena;
            }
            Console.WriteLine("");
            Console.WriteLine("pocet darku: " + pocetDarecku);
            Console.WriteLine("celkova cena: " + celkovaCena);
            Console.WriteLine("");
            Console.WriteLine("stiskni enter pro ukonceni");

            while (true)
            {
                ConsoleKeyInfo input = Console.ReadKey();
                if (input.Key == ConsoleKey.Enter) { return; }
            }

        }

        static void VypisStromek(int vyska)
        {
            int hvezdicekVRade = -1;
            int maxHvezdicek = vyska + vyska - 1;
            int stred = vyska;
            string mezery;
            string hvezdy;


            for (int i = 1; i <= vyska; i++)
            {
                hvezdicekVRade +=2;
                mezery = new string(' ', vyska - i);
                hvezdy = new string('*', hvezdicekVRade);
                Console.WriteLine(mezery + hvezdy + mezery);
            }
            for (int i = 0;i <= vyska/2; i++)
            {
                mezery = new string(' ', vyska - 1);
                Console.WriteLine(mezery+"*"+ mezery);
            }
        }
    }
}
