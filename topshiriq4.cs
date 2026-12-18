using System;
using System.Linq;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- MENING PORTFOLIO DASTURIM ---");
            Console.WriteLine("1. Parolni tekshirish");
            Console.WriteLine("2. Faktorialni hisoblash");
            Console.WriteLine("3. Eng katta sonni topish");
            Console.WriteLine("0. Chiqish");
            Console.Write("Tanlovingizni kiriting: ");

            string tanlov = Console.ReadLine();

            switch (tanlov)
            {
                case "1":
                    Console.Write("Parolni kiriting: ");
                    string p = Console.ReadLine();
                    bool kuchli = p.Length >= 8 && p.Any(char.IsUpper) && p.Any(char.IsLower) && p.Any(char.IsDigit) && p.Any(c => "!@#$%".Contains(c));
                    Console.WriteLine(kuchli ? "Parol kuchli!" : "Parol kuchsiz!");
                    break;

                case "2":
                    Console.Write("Son kiriting: ");
                    int n = int.Parse(Console.ReadLine());
                    long f = 1;
                    for (int i = 2; i <= n; i++) f *= i;
                    Console.WriteLine($"{n}! = {f}");
                    break;

                case "3":
                    Console.WriteLine("Eng katta son (10, 55, 32, 99, 4): " + EngKattaSonniTop(10, 55, 32, 99, 4));
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Noto'g'ri tanlov!");
                    break;
            }
        }
    }

    static int EngKattaSonniTop(params int[] sonlar)
    {
        int max = sonlar[0];
        foreach (int s in sonlar) if (s > max) max = s;
        return max;
    }
}
