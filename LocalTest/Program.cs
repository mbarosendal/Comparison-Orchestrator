using LocalTest.Tests;

namespace LocalTest
{
    class Program
    {
        static void Main(string[] args)
        {
            bool TestsChosen = false;

            //ContentHashTest.Run(); TestsChosen = true;

            //DateTimeParsingTest.Run(); TestsChosen = true;

            if (!TestsChosen)
                Console.WriteLine("Tests are commented out. Uncomment a test to run it.");

            // ============ alphanumeric playground ====================

            string raw = "122";          

            if (raw.Length == 1 && char.IsLetter(raw[0]))
            { 
                // then we know it's a single letter (A or a, z, Y etc), so we can safely parse it to char ?
                if(char.TryParse(raw, out char charValue))
                    Console.WriteLine("It's a char! " + charValue);
            }
            else if (int.TryParse(raw, out int intValue))
            {
                Console.WriteLine("It's an int! " + intValue);
            }
            else if (double.TryParse(raw, out double doubleValue)) // works with comma as separator?
            {
                Console.WriteLine("It's a double! " + doubleValue);
            }
            else
                {
                    Console.WriteLine("It's something else! " + raw);
            }



            Console.WriteLine("\n\nPress ENTER to exit...");
            Console.ReadLine();
        }
    }
}