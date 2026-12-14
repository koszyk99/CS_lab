using System;

// nazwa folderu i nazwa projektu muszą być takie same
namespace PierwszyProjekt
{
    // klasa Program jest domyślną klasą, która zawiera metodę Main
    internal class Program
    {
        static void Main(string[] args)
        {
            int licznik = 0;

            while (licznik > 0)
            {
                Console.WriteLine("Wartosc: " + licznik);
                licznik++;
            }

            do
            {
                Console.WriteLine("Wartosc: " + licznik);
            }
            while (licznik > 0);
        }
    }
}