using System;

public class SystemLogowania
{
    public static void Main(string[] args)
    {   
		bool zalogowany = false; // za pomocą zmiennej typu bool będziemy w stanie zapamiętać czy udało nam się zalogować
        int proby = 0; // zmienna przechowująca liczbę prób logowania

        while (!zalogowany && proby < 5)
        {
            // w tym miejscu uzupełnij kod obsługujący wpisywanie hasła
        	Console.Write("Wprowadz haslo:");
            string haslo = Console.ReadLine();

    		if (haslo == "tajnehaslo")
            {
                zalogowany = true; // jeśli hasło jest poprawne, ustawiamy zmienną zalogowany na true
            }
            else
            {
                proby++; // zwiększamy liczbę prób
                Console.WriteLine("Niepoprawne haslo, sprobuj ponownie. Proba: " + proby + " z 5.");
            }    
        }

        if (zalogowany)
        {
            Console.WriteLine("Zalogowano pomyslnie!");
        }
        else
        {
            Console.WriteLine("Przekroczono limit prob logowania.");
        }
    }
}