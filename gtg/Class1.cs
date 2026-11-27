////1

//using System;
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("\"It's easy to win forgiveness for being wrong; being right is what gets you into real trouble\".");
//    }
//}

////2

//using System;

//class Program
//{
//    static void Main()
//    {
//        double sumik = 0;
//        double product = 1;
//        double min, max;

//        Console.Write("Введіть число 1: ");
//        double number = Convert.ToDouble(Console.ReadLine());

//        min = number;
//        max = number;
//        sumik += number;
//        product *= number;

//        for (int i = 2; i <= 5; i++)
//        {
//            Console.Write("Введіть число " + i + ": ");
//            number = Convert.ToDouble(Console.ReadLine());

//            sumik += number;
//            product *= number;

//            if (number > max)
//                max = number;

//            if (number < min)
//                min = number;
//        }

//        Console.WriteLine("Сума: " + sumik);
//        Console.WriteLine("Максимум: " + max);
//        Console.WriteLine("Мінімум: " + min);
//        Console.WriteLine("Добуток: " + product);
//    }
//}
////3

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть шестизначне число: ");
//        int number = Convert.ToInt32(Console.ReadLine());

//        if (number < 100000 || number > 999999)
//        {
//            Console.WriteLine("Потрібно ввести шестизначне число!");
//            return;
//        }

//        int reversed = 0;

//        while (number > 0)
//        {
//            int digit = number % 10;
//            reversed = reversed * 10 + digit;
//            number /= 10;
//        }

//        Console.WriteLine("Перевернуте число: " + reversed);
//    }
//}
////4

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть початок діапазону: ");
//        int a = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Введіть кінець діапазону: ");
//        int b = Convert.ToInt32(Console.ReadLine());

//        if (a > b)
//        {
//            int temp = a;
//            a = b;
//            b = temp;
//        }

//        long first = 0;
//        long second = 1;

//        Console.WriteLine("Числа Фібоначчі:");

//        while (first <= b)
//        {
//            if (first >= a)
//            {
//                Console.Write(first + " ");
//            }

//            long next = first + second;
//            first = second;
//            second = next;
//        }
//    }
//}
////5

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть A: ");
//        int a = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Введіть B: ");
//        int b = Convert.ToInt32(Console.ReadLine());

//        if (a <= 0 || a >= b)
//        {
//            Console.WriteLine("Неправильні значення!");
//            return;
//        }

//        for (int i = a; i <= b; i++)
//        {
//            for (int j = 1; j <= i; j++)
//            {
//                Console.Write(i);
//            }

//            Console.WriteLine();
//        }
//    }
//}
////6

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть довжину лінії: ");
//        int length = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Введіть символ заповнювач: ");
//        char symbol = Convert.ToChar(Console.ReadLine());

//        Console.WriteLine("1 Горизонтальна");
//        Console.WriteLine("2 Вертикальна");
//        Console.Write("Ваш вибір: ");

//        int choice = Convert.ToInt32(Console.ReadLine());

//        if (choice == 1)
//        {
//            for (int i = 0; i < length; i++)
//            {
//                Console.Write(symbol);
//            }
//        }
//        else if (choice == 2)
//        {
//            for (int i = 0; i < length; i++)
//            {
//                Console.WriteLine(symbol);
//            }
//        }
//        else
//        {
//            Console.WriteLine("Неправильний вибір!");
//        }
//    }
//}
////7

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть число N: ");
//        int n = Convert.ToInt32(Console.ReadLine());

//        Console.WriteLine("Числа паліндроми:");

//        for (int i = 1; i <= n; i++)
//        {
//            int number = i;
//            int reversed = 0;

//            while (number > 0)
//            {
//                int digit = number % 10;
//                reversed = reversed * 10 + digit;
//                number /= 10;
//            }

//            if (i == reversed)
//            {
//                Console.Write(i + " ");
//            }
//        }
//    }
//}
////8

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть висоту піраміди: ");
//        int n = Convert.ToInt32(Console.ReadLine());

//        for (int i = 1; i <= n; i++)
//        {
//            for (int j = 1; j <= i; j++)
//            {
//                Console.Write(j + " ");
//            }

//            Console.WriteLine();
//        }
//    }
//}
