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
        double netto = cenaJednostkowa * ilosc;

        // 2) Rabat: 10% jeśli (netto > 300) LUB posiadamy kartę
        double rabatProcent = (netto > 300 || kartaLojalnosciowa) ? 0.10 : 0.0; 
        double rabatKwota = netto * rabatProcent;

        // 3) Kwota po rabacie
        double poRabacie = netto - rabatKwota;

        // 4) Dostawa: darmowa gdy (poRabacie >= prog) LUB karta
        double kosztDostawy = (poRabacie >= progDarmowejDostawy || kartaLojalnosciowa) ? 0.0 : kosztDostawyBazowy;

        // 5) VAT i brutto
        double vat = poRabacie * stawkaVAT;
        double brutto = vat + poRabacie + kosztDostawy;

        // 6) Status dostawy (operator ?:)
        string statusDostawy = (kosztDostawy == 0.0) ? "Darmowa dostawa" : "Płatna dostawa";

        // 7) Drobne zamówienie (wyrażenie logiczne)
        bool drobneZamowienie = (ilosc < 5 && poRabacie < 100);

        // Prezentacja wyników
        Console.WriteLine($"Ilość: {ilosc}, Cena/szt.: {cenaJednostkowa:F2} zł");
        Console.WriteLine($"Netto: {netto:F2} zł");
        Console.WriteLine($"Rabat: {rabatKwota:F2} zł ({rabatProcent:P0})");
        Console.WriteLine($"Po rabacie: {poRabacie:F2} zł");
        Console.WriteLine($"Dostawa: {kosztDostawy:F2} zł  → {statusDostawy}");
        Console.WriteLine($"VAT (23%): {vat:F2} zł");
        Console.WriteLine($"Do zapłaty (brutto): {brutto:F2} zł");
        Console.WriteLine($"Drobne zamówienie? -> {drobneZamowienie}");
    }
}