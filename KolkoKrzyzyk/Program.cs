using System;

namespace KolkoKrzyzyk
{
    internal class Program
    {
        const int Kolko = -1;
        const int Krzyzyk = 1;
        const int Puste = 0;
        static void Main(string[] args)
        {
            int[,] plansza =
            {
                {Puste, Puste, Puste},
                {Puste, Puste, Puste},
                {Puste, Puste, Puste}
            };

            int aktualnyGracz = Kolko;
            bool koniec = false;

            do
            {
                Console.Clear();
                for (int y = 0;y < 3;y++)
                {
                    for (int x = 0;x < 3;x++)
                    {
                        switch (plansza[y,x])
                        {
                            case Kolko:
                                Console.Write("O"); break;
                            case Krzyzyk:
                                Console.Write("X"); break;
                            case Puste:
                                Console.Write(" "); break;
                        }

                        if (x < 2)
                            Console.Write("|");
                    }
                    
                    if (y < 2)
                        Console.WriteLine("\n-+-+-");
                }
                Console.WriteLine();
                
                if (aktualnyGracz == Kolko)
                {
                    Console.WriteLine("Gra gracz Kolko");
                }
                else
                {
                    Console.WriteLine("Gra gracz Krzyzyk");
                }

                while (true)
                {
                    int x = -1;
                    int y = -1;

                    Console.Write("Podaj X: ");
                    
                    if (int.TryParse(Console.ReadLine(), out x) == false)
                    {
                        x = -1;
                    }

                    Console.Write("Podaj Y: ");
                    
                    if (int.TryParse(Console.ReadLine(), out y) == false)
                    {
                        y = -1;
                    }

                    if (x>0 && y>0 && x<4 && y<4 && plansza[ y-1, x-1 ] == Puste)
                    {
                        plansza[ y-1,x-1 ] = aktualnyGracz;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Niepoprawne dane!");
                    }
                }

                int iloscWolnychPol = 0;

                for (int i = 0; i < 3; i++)
                {
                    int wiersz = 0;
                    int kolumna = 0;

                    for (int j = 0; j < 3; j++)
                    {
                        if (plansza[i, j] == Puste)
                            iloscWolnychPol++;
                        wiersz += plansza[i, j];
                        kolumna += plansza[j, i];
                    }

                    if (wiersz == aktualnyGracz * 3 || kolumna == aktualnyGracz * 3)
                    {
                        Console.WriteLine("Wygrana!");
                        koniec = true;
                        break;
                    }
                }

                int przekatna1 = 0;
                int przekatna2 = 0;

                for (int i = 0; i < 3; i++)
                {
                    przekatna1 += plansza[i, i];
                    przekatna2 += plansza[2 - i, i];
                }

                if (przekatna1 == aktualnyGracz * 3 || przekatna2 == aktualnyGracz * 3)
                {
                    Console.WriteLine("Wygrana!");
                    koniec = true;
                }

                if (iloscWolnychPol == 0 && !koniec)
                {
                    Console.WriteLine("REMIS!");
                    koniec = true;
                }

                aktualnyGracz = aktualnyGracz * -1;
            }
            while (koniec == false);
        }
    }
}