using ComparisonOrchestrator;
using LocalTest.Tests;
using System.Globalization;

namespace LocalTest
{
    class Program
    {
        static void Main(string[] args)
        {
            bool TestsChosen = false;

            //ContentHashTest.Run(); TestsChosen = true;

            DateTimeParsingTest.Run(); TestsChosen = true;

            //VersionTest.Run(); TestsChosen = true;

            if (!TestsChosen)
                Console.WriteLine("Tests are commented out. Uncomment a test to run it.");               

            Console.WriteLine("\n\nPress ENTER to exit...");
            Console.ReadLine();
        }
    }
}