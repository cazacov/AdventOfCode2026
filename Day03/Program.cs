namespace Day03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day 3");

            var input = ReadInput();
            Puzzle1(input);
            Puzzle2(input);
            Console.ReadLine();
        }

        private static void Puzzle1(List<string> input)
        {
            Console.Write("Puzzle 1: ");

            var width = input[0].Length;
            var height = input.Count;

            int squares = 0;

            for (var top = 0; top < height - 1; top++)
            {
                for (var left = 0; left < width - 1; left++)
                {
                    if (IsTree(top, left, input))
                    {
                        var maxHeight = height - top;
                        var maxWidth = width - left;
                        var maxLength = Math.Min(maxHeight, maxWidth);
                        for (int l = 2; l <= maxLength; l++)
                        {
                            if (IsTree(top, left + l - 1, input)
                                && IsTree(top + l - 1, left, input)
                                && IsTree(top + l - 1, left + l - 1, input))
                            {
                                squares++;
                            }

                        }
                    }
                }
            }
            Console.WriteLine(squares);
        }

        private static void Puzzle2(List<string> input)
        {
            Console.Write("Puzzle 2: ");

            var width = input[0].Length;
            var height = input.Count;

            int squares = 0;

            for (var top = 0; top < height - 1; top++)
            {
                for (var left = 0; left < width - 1; left++)
                {
                    if (IsTree(top, left, input))
                    {
                        //  top corner, if there are many the most left one.
                        var maxYOffset = height - top - 1;
                        var maxXOffset = width - left - 1;
                        for (int yOff = 0; yOff <= maxYOffset; yOff++)
                        {
                            for (int xOff = 1; xOff <= maxXOffset; xOff++)
                            {
                                if (IsTreeSafe(top + yOff, left + xOff, height, width, input)
                                    && IsTreeSafe(top + yOff + xOff, left + xOff - yOff, height, width, input)
                                    && IsTreeSafe(top + xOff, left + - yOff, height, width, input))
                                {
                                    squares++;
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine(squares);
        }

        private static bool IsTree(int y, int x, List<string> input)
        {
            return input[y][x] == '#';
        }

        private static bool IsTreeSafe(int y, int x, int height, int width, List<string> input)
        {
            if (y < 0 || x < 0 || y >= height || x >= width) {  
                return false; 
            }
            return input[y][x] == '#';
        }

        private static List<string> ReadInput()
        {
            return File.ReadAllLines("input.txt").ToList();
        }
    }
}
