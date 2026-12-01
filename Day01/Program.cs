namespace Day01
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Day 1");
            var input = ReadInput();
            Puzzle1(input);
            Puzzle2(input);
            Console.ReadLine();
        }

        private static void Puzzle1(List<int> input)
        {
            Console.Write("Puzzle 1: ");

            var threeMostCommon = input
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .ToList();
            var result = threeMostCommon.Aggregate(1L, (x, y) => x * y);
            Console.WriteLine(result);
        }

        private static void Puzzle2(List<int> input)
        {
            Console.Write("Puzzle 2: ");

            var threeLessCommon = input
                .GroupBy(x => x)
                .OrderBy(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .ToList();
            var result = threeLessCommon.Aggregate(1L, (x, y) => x * y);
            Console.WriteLine(result);
        }


        public static List<int> ReadInput()
        {
            return File
                .ReadAllLines("input.txt")
                .Select(int.Parse)
                .ToList();
        }
    }
}
