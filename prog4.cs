/* Mariano, Careen Joana */

using System;

class Program
{
    static void Main(string[] args)
    {
        int squareSum = 0;
        for (int i = 1; i <= 10; i++)
        {
            squareSum += i * i;
        }
        Console.WriteLine(squareSum);
    }
}
