namespace Mission2Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.WriteLine();

            // Get the number of rolls from the user
            Console.Write("How many dice rolls would you like to simulate? ");
            int numberOfRolls = Convert.ToInt32(Console.ReadLine());

            // Create the DiceSimulator and simulate the rolls
            DiceSimulator simulator = new DiceSimulator();
            int[] rollResults = simulator.SimulateRolls(numberOfRolls);

            // Display the results as a histogram
            DisplayHistogram(rollResults, numberOfRolls);

            Console.WriteLine();
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }

        static void DisplayHistogram(int[] rollResults, int totalRolls)
        {
            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine("Total number of rolls = " + totalRolls + ".");
            Console.WriteLine();

            // Display histogram for sums 2 through 12
            for (int sum = 2; sum <= 12; sum++)
            {
                // Calculate the percentage and round to nearest integer
                double percentage = (double)rollResults[sum] / totalRolls * 100;
                int asteriskCount = (int)Math.Round(percentage);

                // Print the sum and the asterisks
                Console.Write(sum + ": ");
                for (int i = 0; i < asteriskCount; i++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
