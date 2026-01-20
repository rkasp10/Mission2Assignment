namespace Mission2Assignment
{
    public class DiceSimulator
    {
        private Random _random;

        public DiceSimulator()
        {
            _random = new Random();
        }

        public int[] SimulateRolls(int numberOfRolls)
        {
            // Array to store counts for sums 2-12
            int[] rollResults = new int[13];

            for (int i = 0; i < numberOfRolls; i++)
            {
                // Roll two 6-sided dice (each die produces 1-6)
                int die1 = _random.Next(1, 7);
                int die2 = _random.Next(1, 7);

                // Calculate sum and increment count
                int sum = die1 + die2;
                rollResults[sum]++;
            }

            return rollResults;
        }
    }
}