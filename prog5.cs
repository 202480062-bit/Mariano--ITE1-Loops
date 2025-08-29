/* Mariano, Careen Joana */

using System;

class Program
{
    static void Main()
    {
       Console.WriteLine("------------- Sum of Odd digits--------------");
		Console.Write("Enter a numbers: ");
		string givenNum = Console.ReadLine();
		
		int sum = 0;
		
		foreach (char c in givenNum)
		{
			if (char.IsDigit(c))
			{
				int digit = c - '0';
				
				if(digit % 2 != 0)
				{
					sum += digit;
				}
			}
		}
		Console.WriteLine("Sum of Odd digits: " + sum);
    }
}
