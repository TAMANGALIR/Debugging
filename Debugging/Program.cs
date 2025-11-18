using System;

namespace DebugExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ask user for input
            Console.Write("Enter marks obtained: ");
            string marksInput = Console.ReadLine();

            Console.Write("Enter total marks: ");
            string totalInput = Console.ReadLine();

            // Use TryParse to safely convert input to integers
            bool isMarksValid = int.TryParse(marksInput, out int marks);
            bool isTotalValid = int.TryParse(totalInput, out int total);

            if (!isMarksValid || !isTotalValid)
            {
                Console.WriteLine("Invalid input! Please enter integer values.");
                return;
            }

            // --- Breakpoint 1: before calculation ---
            // Calculate percentage
            double percentage = marks / total * 100;  // Problematic line
            // --- Breakpoint 2: after calculation ---

            // Print the result
            Console.WriteLine($"Percentage: {percentage}%");
        }
    }
}
