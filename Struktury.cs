using System;

namespace Struktury
{
    internal class Program
    {
        struct Osoba
        {
            string Imie;
            string Nazwisko;
            int Wiek;

            public void WyswietlDane()
            {
                Console.WriteLine($"Imie: {Imie}, Nazwisko: {Nazwisko}, Wiek; {Wiek}");
            }
            public string PobierzImie()
            {
                return Imie;
            }
            public string PobierzNazwisko()
            {
                return Nazwisko;
            }
            public int PobierzWiek()
            {
                return Wiek;
            }

            public void WprowadzImie()
            {
                do
                {
                    Console.Write("Podaj imie: ");
                    Imie = Console.ReadLine();
                }
                while (string.IsNullOrEmpty(Imie));
            }

            public void WprowadzNazwisko()
            {
                do
                {
                    Console.Write("Podaj nazwisko: ");
                    Nazwisko = Console.ReadLine();
                }
                while (string.IsNullOrEmpty(Nazwisko));
            }

            public void WprowadzWiek()
            {
                do
                {
                    Console.Write("Podaj wiek: ");
                    if (int.TryParse(Console.ReadLine(), out Wiek) == true);
                    {
                        Console.WriteLine("Niepoprawny format danych");
                    }
                }
                while (Wiek <= 0);
            }
        }

        static void Main(string[] args)
        {
            Osoba o = new Osoba();
            o.WprowadzImie();
            o.WprowadzNazwisko();
            o.WprowadzWiek();
            o.WyswietlDane();
        }
    }
}