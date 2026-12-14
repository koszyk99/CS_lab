using System;

class Program
{
    static void Main(string[] args)
    {
        // Zmienne do if
        int a = 10;
        int b = 3;

        // Zmienne do parzystości i nieparzystości
        int n = 9;

        // Zmienne do switch
        int day = 3;


        // Instrukcja warunkowa if
        if (a > b)
        {
            Console.WriteLine("a jest większe od b");
        }
        else if (a < b)
        {
            Console.WriteLine("a jest mniejsze od b");
        }
        else
        {
            Console.WriteLine("a jest równe b");
        }


        // Instrukcja warunkowa do sprawdzania parzystości i nieparzystości
        string wynik = (n % 2 == 0) ? "n jest parzysta" : "n jest nieparzysta";
        Console.WriteLine(wynik);
    

        // Instrukcja warunkowa switch
        switch (day)
        {
            case 1:
                Console.WriteLine("poniedziałek");
                break;
            case 2:
                Console.WriteLine("wtorek");
                break;
            case 3:
                Console.WriteLine("środa");
                break;
            case 4:
                Console.WriteLine("czwartek");
                break;
            case 5:
                Console.WriteLine("piątek");
                break;
            case 6:
                Console.WriteLine("sobota");
                break;
            case 7:
                Console.WriteLine("niedziela");
                break;
            default:
                Console.WriteLine("Nieznany dzień");
                break;
        }
    }
}