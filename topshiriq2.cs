using System;

class Program
{
    static void Main()
    {
        Console.Write("Son kiriting: ");
        int n = int.Parse(Console.ReadLine());

        long rekursivNatija = FaktorialRekursiv(n);
        long iterativNatija = FaktorialIterativ(n);

        Console.WriteLine($"Rekursiv usul natijasi: {rekursivNatija}");
        Console.WriteLine($"Iterativ usul natijasi: {iterativNatija}");

        if (rekursivNatija == iterativNatija)
        {
            Console.WriteLine("Ikkala usul natijasi bir xil!");
        }
    }

    // Рекурсивдүү ыкма
    static long FaktorialRekursiv(int n)
    {
        if (n <= 1) return 1;
        return n * FaktorialRekursiv(n - 1);
    }

    // Итеративдүү (цикл) ыкма
    static long FaktorialIterativ(int n)
    {
        long natija = 1;
        for (int i = 2; i <= n; i++)
        {
            natija *= i;
        }
        return natija;
    }
}
