using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // TODO: Zaimplementuj prostą pętlę programu (np. while(true)),
        //       w której:
        //       - wyświetlasz menu,
        //       - pobierasz wybór użytkownika,
        //       - wywołujesz odpowiednią metodę obsługującą figurę,
        //       - kończysz działanie po wyborze „Wyjście”.

        // W tej metodzie NIE umieszczaj logiki obliczeń ani powtarzanego wczytywania.
        while (true)
        {
            WyswietlMenu();
            Console.Write("Wybierz opcje: ");
            string wybor = Console.ReadLine();
            Console.WriteLine();

            switch (wybor)
            {
                case "1": UzyjKola(); break;
                case "2": UzyjProstokata(); break;
                case "3": UzyjTrojkata(); break;
                case "0": return;
                default:
                    Console.WriteLine("\nNieprawidłowa opcja. Spróbuj ponownie. \n");
                    break;
            }
        }       
    }

    // TODO: Napisz metodę wyświetlającą menu (bez pobierania danych),
    //       np. WyswietlMenu(), która wypisuje opcje: koło, prostokąt, trójkąt, wyjście.
    static void WyswietlMenu()
    {
        Console.WriteLine("\n===== Kalkulator pól figur =====");
        Console.WriteLine("1. Pole koła");
        Console.WriteLine("2. Pole prostokąta");
        Console.WriteLine("3. Pole trójkąta");
        Console.WriteLine("0. Wyjśce");
    }

    // TODO: Napisz metodę wczytującą liczbę typu double z walidacją,
    //       np. CzytajDouble(string prompt).
    //       - Pokaż 'prompt'
    //       - Czytaj linię
    //       - Spróbuj sparsować (double.TryParse z kulturą bieżącą lub invariant)
    //       - Jeśli błąd, poproś ponownie; jeśli OK, zwróć wartość.
    static double CzytajDouble(string prompt)
    {
        double liczba;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out liczba))
                return liczba;
            Console.WriteLine("Błąd: Wprowadź poprawną liczbę.");
        }
    }

    // TODO: Napisz metodę PoleKola(double r), która zwraca double.
    //       - Zastosuj wzór na pole koła.
    static double PoleKola(double r) => Math.PI * r * r;
    
    // TODO: Napisz metodę PoleProstokata(double a, double b), która zwraca double.
    static double PoleProstokata(double a, double b) => a * b;

    // TODO: Napisz metodę PoleTrojkata(double a, double h), która zwraca double.
    static double PoleTrojkata(double a, double h) => 0.5 * a * h;

    // TODO: Napisz metody obsługujące każdą figurę (bez logiki menu):
    //       - ObsluzKolo(): pyta o promień (CzytajDouble), liczy pole (PoleKola), wyświetla wynik.
    //       - ObsluzProstokat(): pyta o a i b, liczy, wyświetla wynik.
    //       - ObsluzTrojkat(): pyta o a i h, liczy, wyświetla wynik.
    static void UzyjKola()
    {
        double r = CzytajDouble("Podaj promień r: ");
        Console.WriteLine($"Pole koła = {PoleKola(r):F2\n}");
    }

    static void UzyjProstokat()
    {
        double a = CzytajDouble("Podaj bok a: ");
        double b = CzytajDouble("Podaj bok b: ");
        Console.WriteLine($"Pole prostokąta = {PoleProstokata(a, b):F2\n}");
    }

    static void UzyjTrojkata()
    {
        double a = CzytajDouble("Podaj bok a: ");
        double h = CzytajDouble("Podaj bok h: ");
        Console.WriteLine($"Pole trójkąta = {PoleTrojkata(a, h):F2\n}");
    }
}
