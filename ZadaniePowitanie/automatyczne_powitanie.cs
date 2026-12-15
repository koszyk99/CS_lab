using System;

class Program
{
    static void Main()
    {
        // Wczytaj dane od użytkownika
        string imie = string.Empty; // pusty łańcuch tekstowy
        string dzial = string.Empty; // pusty łańcuch tekstowy
        
        do
        {
            Console.Write("Podaj imię nowego pracownika: ");
            imie = Console.ReadLine();
        }
        while (string.IsNullOrEmpty(imie) == true);
        
        // TODO: Dopisz kod wprowadzanie działu - pamiętaj aby nazwa działu była w formacie WIELKIE_LITERY
        do
        {
            Console.Write("Podaj nazwe dzialu nowego pracownika: ");
            dzial = Console.ReadLine();
        }
        while (string.IsNullOrEmpty(dzial) == true);

        dzial = dzial.ToUpper(); // zamiana na wielkie litery
        
        // TODO: Połącz dane w jedno zdanie z powitaniem
        // string powitanie = ...
        string powitanie = $"Witaj {imie} w dziale {dzial}!";

        // TODO: Wyświetl wynik na ekranie
        // Console.WriteLine(powitanie);
        Console.WriteLine(powitanie);
    }
}