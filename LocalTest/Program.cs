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

            //DateTimeParsingTest.Run(); TestsChosen = true;

            VersionTest.Run(); TestsChosen = true;


            if (!TestsChosen)
                Console.WriteLine("Tests are commented out. Uncomment a test to run it.");

            // ============ alphanumeric playground ====================

            //string raw = "1.22";

            //if (raw.Length == 1 && char.IsLetter(raw[0]))
            //{ 
            //    // then we know it's a single letter (A or a, z, Y etc), so we can safely parse it to char ? Although also catches non-roman letters
            //    if(char.TryParse(raw, out char charValue))
            //        Console.WriteLine("It's a char! " + charValue.ToString(CultureInfo.InvariantCulture));
            //}
            //else if (int.TryParse(raw, out int intValue))
            //{
            //    Console.WriteLine("It's an int! " + intValue.ToString(CultureInfo.InvariantCulture)); // Compare S:2 and D:1 = Should Upload
            //}
            //else if (decimal.TryParse(raw, out decimal doubleValue)) // works with both comma and period, but prints period numbers without period (1.22 becomes 122)
            //{
            //    Console.WriteLine("It's a decimal! " + doubleValue.ToString(CultureInfo.InvariantCulture)); // Compare S:2.2 and D:1.1 = Should Upload, but S:2,2 and D:1,1 = Should Not Upload
            //}
            //else
            //    {
            //    Version.TryParse(raw, out Version versionValue);
            //    Console.WriteLine("It's something else! " + raw);
            //    // Print to ResultMessage...
            //}

            Console.WriteLine("\n\nPress ENTER to exit...");
            Console.ReadLine();
        }
    }
}