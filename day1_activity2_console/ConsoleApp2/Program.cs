using System.Drawing;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your firstname:");
            string firstname = Console.ReadLine();
            Console.Write("Enter your lastname:");
            string lastname = Console.ReadLine();
            Console.Write("Enter your Favourite color:");
            string favcolor = Console.ReadLine();
            Console.WriteLine($"userbio:{firstname} {lastname}'s favourite color is {favcolor}.");
        } 
    }
}
