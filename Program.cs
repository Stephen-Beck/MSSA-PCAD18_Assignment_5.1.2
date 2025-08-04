/*
Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
    Restriction: Keep input as integer value!

Test Data :
    Enter a number: 1234
    
    Expected Output :
        The sum of the digits of the number 1234 is : 10
*/

namespace Assignment_5._1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Get user's input; make sure it is an integer
            int userInput;
            while (true)
            {
                Console.Write("Enter an integer number: ");
                if (!int.TryParse(Console.ReadLine(), out userInput))
                    Console.Write("Invalid entry. ");
                else 
                    break;
            }

            Console.WriteLine($"The sum of the digits of the number {userInput} is: {SumDigits(userInput)}");
        }

        static int SumDigits(int userInput)
        {
            int sum = 0;

            // While I could restrict the user from inputting a negative number, I will simply take the absolute of the input
            // I am making the assumption that the negative sign is ignored rather than the first digit being considered a negative number
            userInput = Math.Abs(userInput);

            // Walk through the number from the last digit to the first, adding each value
            while (userInput > 0)
            {
                sum += userInput % 10;
                userInput /= 10;
            }

            return sum;
        }
    }
}
