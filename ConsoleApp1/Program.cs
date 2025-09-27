// Task 1: Verilmish ededin 2 quvveti olub olmadigini tapmaq
//int n = int.Parse(Console.ReadLine());

//while (n % 2 == 0)
//{
//    n /= 2;
//}

//if (n == 1)
//    Console.WriteLine("quvvetidir");
//else
//    Console.WriteLine("quvveti deyil");

// Task 2: Verilmish ededin mertebelerini ekrana cap etmek
//int num = 52392;
//while (num > 0)
//{
//    int digit = num % 10;
//    Console.WriteLine(digit);
//    num /= 10;
//}

// Task 3: Verilmish ededin sade ve ya murekkeb oldugunu tapmaq
//int n = int.Parse(Console.ReadLine());

//if (n <= 1)
//{
//    Console.WriteLine("Murekkebdir");
//    return;
//}

//bool sade = true;

//for (int i = 2; i < n; i++)
//{
//    if (n % i == 0)
//    {
//        sade = false;
//        break;
//    }
//}

//if (sade)
//    Console.WriteLine("Sadedir");
//else
//    Console.WriteLine("Murekkebdir");

//Task:4 1 ile 100 araligindaki cüt ededlerin cemini tapan algorithm
//int sum = 0;

//for (int i = 1; i <= 100; i++)
//{
//    if (i % 2 == 0)
//    {
//        sum += i;
//    }
//}
//Console.WriteLine(sum);