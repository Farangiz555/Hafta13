using System;

class Program
{
    static void Main()
    {
        // Методго каалаганча сан берүүгө болот
        int engKatta = EngKattaSonniTop(12, 45, 7, 89, 23, 56);
        Console.WriteLine($"Berilgan sonlar ichida eng kattasi: {engKatta}");
    }

    // params ачкыч сөзү аркылуу чексиз сандагы аргументтерди кабыл алуучу метод
    static int EngKattaSonniTop(params int[] sonlar)
    {
        if (sonlar.Length == 0)
        {
            throw new ArgumentException("Kamida bitta son kiritilishi kerak!");
        }

        int max = sonlar[0];
        foreach (int son in sonlar)
        {
            if (son > max)
            {
                max = son;
            }
        }
        return max;
    }
}
