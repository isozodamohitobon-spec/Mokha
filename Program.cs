using System;

class Program 
{
    static void Main()
    {

        Console.Write("Сколько тебе лет?");
        int age = int.Parse(Console.ReadLine());
        int nextAge = age + 1;
        Console.WriteLine($"Через год тебе будет (nextAge) лет");
    }
}