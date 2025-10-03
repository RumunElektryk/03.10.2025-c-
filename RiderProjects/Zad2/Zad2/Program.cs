using System;

class Program
{
    static void Main()
    {
        
        Console.Write("Podaj swoje imię: ");
        string imie = Console.ReadLine();

        
        Console.Write("Ile wiadomości otrzymałeś/aś? ");
        string wiadomosciTekst = Console.ReadLine();

        
        int liczbaWiadomosci;
        if (int.TryParse(wiadomosciTekst, out liczbaWiadomosci))
        {
         
            string liczbaSformatowana = liczbaWiadomosci.ToString("D2");

        
            Console.WriteLine($"Użytkownik {imie} ma {liczbaSformatowana} wiadomości.");
        }
        else
        {
            Console.WriteLine("Nieprawidłowa liczba wiadomości.");
        }
    }
}