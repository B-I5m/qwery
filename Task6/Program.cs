using System;

using System;


        Console.Write("Введите число мой Рап: ");
        try
        {
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine("Ты ввели число: " + number);
        }
        catch
        {
            Console.WriteLine("Invalid input, please enter a number!");
        }

