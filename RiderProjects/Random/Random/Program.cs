using System;

class Program
{
    static void Main()
    {
    
        Random losuj = new Random();

      
        int wynik = losuj.Next(0, 2); 

        
        string rezultat = wynik == 0 ? "orzeł" : "reszka";

        Console.WriteLine($"Wynik rzutu monetą: {rezultat}");
    }
}