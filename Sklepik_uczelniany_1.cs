using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Kalkulator kosztu zakupu ===");

        int liczbaSztuk = 0;
        decimal cena = 0;
        bool poprawneDane = false;

        // Wczytywanie liczby sztuk
        while (!poprawneDane)
        {
            Console.Write("Podaj liczbę sztuk: ");
            string dane = Console.ReadLine();

            // TODO: uzupelnij kod wczytywana liczbySztuk
            // jeśli konwersja się powiedzie i wartość > 0 -> ustaw poprawneDane = true
            // w przeciwnym razie wyświetl komunikat o błędzie
            if (int.TryParse(dane, out liczbaSztuk) && liczbaSztuk > 0)
            {
                poprawneDane = true;
            }
            else
            {
                Console.WriteLine("Blad, podaj liczbe calkowita (np. 3).");
            }
        }

        // Zeruje flagę przed drugą pętlą, aby program mógł osobno walidować cenę.
        poprawneDane = false;

        // Wczytywanie ceny jednej sztuki
        while (!poprawneDane)
        {
            Console.Write("Podaj cenę jednej sztuki: ");
            string dane = Console.ReadLine();
            dane = dane.Replace(',', '.');

            // TODO: uzupelnij kod wczytywania ceny jednej sztuki
            // jeśli konwersja się powiedzie i wartość > 0 -> ustaw poprawneDane = true
            // w przeciwnym razie wyświetl komunikat o błędzie
            if (decimal.TryParse(dane, out cena) && cena > 0)
            {
                poprawneDane = true;
            }
            else
            {
                Console.WriteLine("Blad, podaj cene (np. 2,50 lub 2.50).");
            }
        }

        // TODO: oblicz łączny koszt i wyświetl wynik z odpowiednim formatem
        decimal lacznyKoszt = liczbaSztuk * cena;
        Console.WriteLine($"Laczny koszt zakupu: {lacznyKoszt:F2} zł");
    }
}