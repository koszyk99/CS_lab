using System;

public class SystemLogowania
{
    public static void Main(string[] args)
    {
        bool zalogowany = false;

        int liczbaProb = 0;
        
        do
        {
            Console.Write("Wprowadz haslo:") ;
            string haslo = Console.ReadLine();
            if (haslo == "tajne") {
                zalogowany = true;
                break;
            }
            liczbaProb++;
        }
        while (liczbaProb < 5);
        
        if (zalogowany == true) 
        {
            Console.WriteLine("Hasło poprawne! Witamy w programie");
        }
        
    }
}