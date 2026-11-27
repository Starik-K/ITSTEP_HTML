////1
//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("1 Фаренгейт у Цельсій");
//        Console.WriteLine("2 Цельсій у Фаренгейт");
//        Console.Write("Ваш вибір: ");

//        int choice = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Введіть температуру: ");
//        double temperature = Convert.ToDouble(Console.ReadLine());

//        if (choice == 1)
//        {
//            double result = (temperature - 32) * 5 / 9;
//            Console.WriteLine("Температура у Цельсіях: " + result);
//        }
//        else if (choice == 2)
//        {
//            double result = temperature * 9 / 5 + 32;
//            Console.WriteLine("Температура у Фаренгейтах: " + result);
//        }
//        else
//        {
//            Console.WriteLine("Неправильний вибір!");
//        }
//    }
//}

////2

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть перше число: ");
//        int a = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Введіть друге число: ");
//        int b = Convert.ToInt32(Console.ReadLine());

//        if (a > b)
//        {
//            int temp = a;
//            a = b;
//            b = temp;
//        }

//        Console.WriteLine("Парні числа в діапазоні:");

//        for (int i = a; i <= b; i++)
//        {
//            if (i % 2 == 0)
//            {
//                Console.Write(i + " ");
//            }
//        }
//    }
//}
////3

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть число: ");
//        int number = Convert.ToInt32(Console.ReadLine());

//        if (number < 0)
//        {
//            Console.WriteLine("Число не є числом Армстронга.");
//            return;
//        }

//        int original = number;
//        int temp = number;
//        int count = 0;
//        int sum = 0;

//        do
//        {
//            count++;
//            temp /= 10;
//        }
//        while (temp > 0);

//        temp = number;

//        do
//        {
//            int digit = temp % 10;
//            sum += (int)Math.Pow(digit, count);
//            temp /= 10;
//        }
//        while (temp > 0);

//        if (sum == original)
//        {
//            Console.WriteLine("Це число Армстронга!");
//        }
//        else
//        {
//            Console.WriteLine("Це не число Армстронга.");
//        }
//    }
//}
