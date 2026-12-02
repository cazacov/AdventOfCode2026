namespace Day02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day 2");

            var input = ReadInput();
            Puzzle1(input);
            Puzzle2(input);
            Console.ReadLine();
        }

        private static void Puzzle1(List<int> waypoints)
        {
            Console.Write("Puzzle 1: ");

            var position = 0;
            foreach (int waypointNumber in waypoints)
            {
                var colorNumber = position % 6;
                position += AdvanceToColor(waypointNumber, colorNumber);
            }
            Console.WriteLine(position);

        }

        private static int AdvanceToColor(int nextColorNumber, int currentColorNumber)
        {
            if (nextColorNumber == currentColorNumber)
            {
                return 6;
            }
            else
            {
                return (nextColorNumber + 6 - currentColorNumber) % 6;
            }
        }

        private static void Puzzle2(List<int> waypoints)
        {
            Console.Write("Puzzle 2: ");

            var counts = new int[] { 0, 0, 0, 0, 0, 0 };
            foreach (var n in waypoints)
            {
                counts[n] += 1;
            }

            var position = 0;
            while (counts.Any(x => x > 0))
            {
                var colorNumber = position % 6;
                if (counts[colorNumber] > 0)
                {
                    position += AdvanceToColor(colorNumber, colorNumber);
                    counts[colorNumber] -= 1;
                }
                else
                {
                    for (var offset = 5; offset > 0; offset--)
                    {
                        var nextColorToTry = (colorNumber + offset) % 6;
                        if (counts[nextColorToTry] > 0)
                        {
                            position += AdvanceToColor(nextColorToTry, colorNumber);
                            counts[nextColorToTry] -= 1;
                            break;
                        }
                    }
                }
            }

            var result = position.ToString();
            Console.WriteLine(result);
        }

        static List<int> ReadInput()
        {
            return File
                .ReadAllLines("input.txt")
                .First()
                .ToList()
                .ConvertAll(c => ToWaypointNumber(c))
                .ToList();
        }

        private static int ToWaypointNumber(Char c)
        {
            var pos = "roygbv".ToCharArray();
            return pos.IndexOf(c);
        }
    }
}
