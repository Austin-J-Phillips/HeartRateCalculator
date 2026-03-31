using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeartRateCalculator
{
    internal class HeartRateTest
    {
        static void Main(string[] args)
        {

            // Display information on what the program does
            Console.WriteLine("========== Target Heart-Rate Calculator ==========");
            Console.WriteLine("\nAnswer the following questions to determine" + "\nyour safe heart rate for exercising.");


            // Prompt user for information
            Console.Write("\nWhat is your name? ");
            string name = Console.ReadLine();

            Console.Write("What is your birth year? ");
            int birthyear = int.Parse(Console.ReadLine());

            // Create object
            HeartRate heartRate = new HeartRate(birthyear);

            // Get class properites, return, display calculated information
            Console.WriteLine($"\nHeart Rate Information for {name}:");
            Console.WriteLine($"Age: {heartRate.GetAge()} years old.");
            Console.WriteLine($"Maximum heart rate: {heartRate.GetMaxHeartRate()} beats/minute.");
            Console.WriteLine($"Minimum target heart rate: {heartRate.GetMinTargetHeartRate():F0} beats/minute.");
            Console.WriteLine($"Maximum target heart rate: {heartRate.GetMaxTargetHeartRate():F0} beats/minute.");

            Console.WriteLine("\n==================================================");

            Console.ReadKey();

        }
    }
}
