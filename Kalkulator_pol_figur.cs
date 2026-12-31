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
            string wybor = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.WriteLine();

            switch (wybor)
            {
                case "1": 
                    ObsluzKola(); 
                    break;
                case "2": 
                    ObsluzProstokat(); 
                    break;
                case "3": 
                    ObsluzTrojkata(); 
                    break;
                case "0": 
                    return;
                default:
                    Console.WriteLine("Nieprawidłowa opcja. Spróbuj ponownie.");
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
        Console.WriteLine("0. Wyjście");
    }

    // TODO: Napisz metodę wczytującą liczbę typu double z walidacją,
    //       np. CzytajDouble(string prompt).
    //       - Pokaż 'prompt'
    //       - Czytaj linię
    //       - Spróbuj sparsować (double.TryParse z kulturą bieżącą lub invariant)
    //       - Jeśli błąd, poproś ponownie; jeśli OK, zwróć wartość.
    static double CzytajDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double liczba)
                && !double.IsNaN(liczba)
                && !double.IsInfinity(liczba))
            {
                return liczba;
            }

            Console.WriteLine("Błąd: Wprowadź poprawną liczbę.");
        }
    }

    static double CzytajDodatniDouble(string prompt)
    {
        while(true)
        {
            double wartosc = CzytajDouble(prompt);
            if (wartosc > 0)
                return wartosc;

            Console.WriteLine("Błąd: Wartość musi być większa od zera.");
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
    static void ObsluzKola()
    {
        double r = CzytajDodatniDouble("Podaj promień r: ");
        Console.WriteLine($"Pole koła = {PoleKola(r):F2}\n");
    }

    static void ObsluzProstokat()
    {
        double a = CzytajDodatniDouble("Podaj bok a: ");
        double b = CzytajDodatniDouble("Podaj bok b: ");
        Console.WriteLine($"Pole prostokąta = {PoleProstokata(a, b):F2}\n");
    }

    static void ObsluzTrojkata()
    {
        double a = CzytajDodatniDouble("Podaj podstawę a: ");
        double h = CzytajDodatniDouble("Podaj wysokość h: ");
        Console.WriteLine($"Pole trójkąta = {PoleTrojkata(a, h):F2}\n");
    }
}
