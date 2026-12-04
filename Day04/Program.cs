namespace Day04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day 4");

            var input = ReadInput();
            Puzzle1(input);
            Puzzle2(input);
            Console.ReadLine();
        }

        private static void Puzzle1(List<string> input)
        {
            Console.Write("Puzzle 1: ");
            int result = input.Sum(x => MinRequiredInstructions(x));
            Console.WriteLine(result);
        }

        private static int MinRequiredInstructions(string s)
        {
        next_l: for (int l = 1; l <= s.Length; l++)
            {

                var maxParts = s.Length / l;
                if (s.Length % l > 0)
                {
                    maxParts += 1;
                }
                var matchChars = new String('?', l).ToArray();
                for (int i = 0; i < l; i++)
                {
                    for (int part = 0; part < maxParts; part++)
                    {
                        if (part * l + i >= s.Length)
                        {
                            break;
                        }
                        if (s[part * l + i] != '?')
                        {
                            if (matchChars[i] != s[part * l + i])
                            {
                                if (matchChars[i] != '?')
                                {
                                    continue next_l;
                                }
                                else
                                {
                                    matchChars[i] = s[part * l + i];
                                }
                            }
                        }
                    }
                }
                return l;
            }
            return s.Length;
        }

        private static void Puzzle2(List<string> input)
        {
            Console.Write("Puzzle 2: ");

            var barcode = "";
            foreach (var part in input)
            {
                barcode += part;
            }
            Console.WriteLine(MinRequiredInstructions(barcode));
        }

        private static List<String> ReadInput()
        {
            return File.ReadAllLines("input.txt").ToList();
        }
    }
}
