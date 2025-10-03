using System;

class Program
{
    static void Main()
    {
        string nazwaUzytkownika = "Jan";
        int liczbaWiadomosci = 5;
        string dodatkowyKomunikat = "Użytkownik " + nazwaUzytkownika + " ma " + liczbaWiadomosci + " wiadomości.";

       
        Console.WriteLine(dodatkowyKomunikat);
    }
}