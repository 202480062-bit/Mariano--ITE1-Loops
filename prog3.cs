/* Mariano, Careen Joana */

using System;

class Program
{
    static void Main(string[] args)
    {
		Console.Write("Enter a base number: ");
		int baseNum = Convert.ToInt32(Console.ReadLine());
		
		Console.Write("Enter exponent (positive integer): ");
		int exponent = Convert.ToInt32(Console.ReadLine());
		
		int result = 1;
		
		for (int i = 0; i < exponent; i++ ) 
		{
			result = result * baseNum;
		}
		Console.WriteLine(baseNum + " raised to " + exponent + " is:" + result );
		
    }
}