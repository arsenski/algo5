using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Пожалуйста выбирете функцию(1 - 3)\n");
        Console.WriteLine("1 -> Цикл() 2-> Последовательность() 3-> Фибаначчи()\n");

        switch (Console.ReadLine())
        {
            case "1": Цикл(); break;
            case "2": Последовательность(); break;
            case "3": Фибаначчи(); break;
        }
    }

    static void Print(string text) => Console.WriteLine(text);

    static void Цикл()
    {
        int i = 0;
        while (i < 1) { Console.Write("Я думаю потом делаю\n"); i++; }
        do { Console.Write("Я делаю потом думаю\n"); i++; } while (i <= 1);

        Console.WriteLine("Конец функции Цикл()\n  ");
    }

    static void Последовательность()
    {
        Console.Write("Введите число: ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int a))
        {
            for (int i = 0; i <= a; ++i)
            {
                if (i % 2 == 0)
                    Print($"{i}");
            }
        }
        else
        {
            Console.WriteLine("Ошибка ввода!");
        }

        Console.WriteLine("Конец Последовательности");
    }

    static void Фибаначчи()
    {
        Console.Write("Введите номер числа Фибаначчи: ");
        {
            Console.WriteLine("Ряд из скольки чисел вы хотите получить? \n");
            int num = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            int a = 0;
            int b = 1;

            int i = 0;

            while (i < num)
            {
                Console.WriteLine(a);

                int c = a + b;
                a = b;
                b = c;

                i++;
            }

        }
    }

}
