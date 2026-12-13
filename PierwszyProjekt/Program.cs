using System;

// nazwa folderu i nazwa projektu muszą być takie same
namespace PierwszyProjekt
{
    // klasa Program jest domyślną klasą, która zawiera metodę Main
    internal class Program
    {
        static void Main(string[] args)
        {
            int liczba = 1;
            
            switch (liczba)
            {
                case 1: Console.WriteLine("Styczeń"); break;
                case 2: Console.WriteLine("Luty"); break;
                case 3: Console.WriteLine("Marzec"); break;
                case 4: Console.WriteLine("Kwiecień"); break;
                default: Console.WriteLine("Inny miesiąc"); break;
            }
        }
    }
}