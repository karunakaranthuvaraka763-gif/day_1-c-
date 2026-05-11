namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number:");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Enter the second number:");
            int num2 = int.Parse(Console.ReadLine());
            int sum = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;
            double quotient = (double)num1 / num2;

            Console.WriteLine($"sum: {sum}");
            Console.WriteLine($"Difference: {difference}");
            Console.WriteLine($"product:{product}");
            Console.WriteLine($"quotient: {quotient:F2}");


































               
        }
    }
}
