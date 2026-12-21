using System;

class Program
{
    static void Main()
    {
        const int Dni = 7;

        // 1) Utwórz tablicę na 7 wartości typu int
        int[] sprzedaz = new int[Dni];

        // 2) Wczytaj dane do tablicy
        Console.WriteLine("Podaj sprzedaż (liczby całkowite) dla kolejnych dni:");
        for (int i = 0; i < Dni; i++)
        {
                while (true)
                {
                    Console.Write($"Dzień {i}: ");
                    if (int.TryParse(Console.ReadLine(), out sprzedaz[i]));
                    {
                        break;
                    }
                    Console.WriteLine("Nieprawidlowa liczba, sprobuj jeszcze raz.");
                }
        }

        // 3) Oblicz sumę i średnią
        int suma = 0;
        for (int i = 0; i < sprzedaz.Length; i++)
        {
            suma += sprzedaz[i];
        }  
		double srednia = (double)suma / sprzedaz.Length;

        // 4) Znajdź maksymalną sprzedaż i indeks dnia
        int max = sprzedaz[0];
        int indeksMax = 0;
        for (int i = 1; i < sprzedaz.Length; i++)
        {
            // TODO: zbuduj kod, ktory wyznaczy maksymalna wartosc
            if (sprzedaz[i] > max)
            {
                max = sprzedaz[i];
                indeksMax = i;
            }
        }

        // 5) Wyświetl wyniki
        Console.WriteLine($"\nSuma: {suma}");
        Console.WriteLine($"Średnia: {srednia}");
        Console.WriteLine($"Maksimum: {max} w dniu {indeksMax}");

        Console.WriteLine("\nWartości (od pierwszego do ostatniego):");
        // TODO: wypisz sprzedaz
        for (int i = 0; i < sprzedaz.Length; i++)
        {
            Console.Write($"{sprzedaz[i]}: ");
        }

        Console.WriteLine("\nWartości (od ostatniego do pierwszego):");
        // TODO: wypisz sprzedaz
        for (int i = sprzedaz.Length - 1; i >= 0; i--)
        {
            Console.Write($"{sprzedaz[i]}: ");
        }

        Console.WriteLine();
    }
}
