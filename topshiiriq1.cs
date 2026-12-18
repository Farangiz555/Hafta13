using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Parolni kiriting: ");
        string parol = Console.ReadLine();

        if (ParolniTekshir(parol))
        {
            Console.WriteLine("Parol kuchli va talablarga javob beradi!");
        }
        else
        {
            Console.WriteLine("Parol kuchsiz! Kamida 8 ta belgi, katta/kichik harf, raqam va (!@#$%) belgilaridan biri bo'lishi kerak.");
        }
    }

    static bool ParolniTekshir(string parol)
    {
        if (parol.Length < 8) return false;

        bool kattaHarf = parol.Any(char.IsUpper);
        bool kichikHarf = parol.Any(char.IsLower);
        bool raqam = parol.Any(char.IsDigit);
        
        // Атайын белгилерди текшерүү (!@#$%)
        string maxsusBelgilar = "!@#$%";
        bool maxsusBelgiBor = parol.Any(c => maxsusBelgilar.Contains(c));

        return kattaHarf && kichikHarf && raqam && maxsusBelgiBor;
    }
}
