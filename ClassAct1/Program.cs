using System;

namespace GymMembershipApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Welcome message
            Console.WriteLine("Welcome to the Gym Membership Registration");
            Console.WriteLine("------------------------------------------");

            // Ask for user input
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter membership type (Monthly / Yearly): ");
            string membershipType = Console.ReadLine();

            Console.Write("Enter start date (e.g. 01/03/2026): ");
            string startDate = Console.ReadLine();

            Console.WriteLine();

            // Print Membership Card
            Console.WriteLine("===== GYM MEMBERSHIP CARD =====");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Membership Type: " + membershipType);
            Console.WriteLine("Start Date: " + startDate);
            Console.WriteLine("===============================");

            Console.WriteLine();

            // Using string interpolation
            Console.WriteLine($"Welcome {name}! Your {membershipType} membership starts on {startDate}.");
        }
    }
}
