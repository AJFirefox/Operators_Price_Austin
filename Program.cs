namespace Operators_Price_Austin
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Create two numbers
            int num1 = 60;
            int num2 = 17;


            // Perform operations
            int sum = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;
            int quotient = num1 / num2;
            int remainder = num1 % num2;


            // Print outcomes
            Console.WriteLine("num1 = " + num1);
            Console.WriteLine("num2 = " + num2);
            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Difference: " + difference);
            Console.WriteLine("Product: " + product);
            Console.WriteLine("Quotient: " + quotient);
            Console.WriteLine("Remainder: " + remainder);

            // Compare
            bool isNum1Greater = num1 > num2;

            Console.WriteLine("Is num1 greater than num2? " + isNum1Greater);
        }
    }
}
