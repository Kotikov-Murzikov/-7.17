
using System;
class Program
{
    static void Main()
    {
        /*Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите p: ");
        int p = int.Parse(Console.ReadLine());*/

        int h = 0;

        for (int i = 1; i <= 9; i++)
        {
            Console.Write($"a {i}: ");
            h += int.Parse(Console.ReadLine());


        }

        bool e = h % 2 == 0;
        Console.WriteLine($"{e}");
    }
}