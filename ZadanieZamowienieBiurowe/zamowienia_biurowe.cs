using System;

class Program
{
    static void Main()
    {
        // Dane wejściowe (możesz zmieniać do testów)
        double cenaJednostkowa = 24.99;
        int ilosc = 12;
        bool kartaLojalnosciowa = true;

        double progDarmowejDostawy = 200.0;
        double kosztDostawyBazowy = 15.0;
        double stawkaVAT = 0.23;

        // 1) Suma netto (arytmetyka)
        double netto = 0.0;

        // 2) Rabat: 10% jeśli (netto > 300) LUB posiadamy kartę
        double rabatProcent = 0.0; 
        double rabatKwota = 0.0;

        // 3) Kwota po rabacie
        double poRabacie = 0.0;

        // 4) Dostawa: darmowa gdy (poRabacie >= prog) LUB karta
        double kosztDostawy = 0.0;

        // 5) VAT i brutto
        double vat = 0.0;
        double brutto = 0.0;

        // 6) Status dostawy (operator ?:)
        string statusDostawy = "";

        // 7) Drobne zamówienie (wyrażenie logiczne)
        bool drobneZamowienie = false;

        // Prezentacja wyników
        Console.WriteLine($"Ilość: {ilosc}, Cena/szt.: {cenaJednostkowa:F2} zł");
        Console.WriteLine($"Netto: {netto:F2} zł");
        Console.WriteLine($"Rabat: {rabatKwota:F2} zł ({rabatProcent:P0})");
        Console.WriteLine($"Po rabacie: {poRabacie:F2} zł");
        Console.WriteLine($"Dostawa: {kosztDostawy:F2} zł  → {statusDostawy}");
        Console.WriteLine($"VAT (23%): {vat:F2} zł");
        Console.WriteLine($"Do zapłaty (brutto): {brutto:F2} zł");
        Console.WriteLine($"Drobne zamówienie? {drobneZamowienie}");
    }