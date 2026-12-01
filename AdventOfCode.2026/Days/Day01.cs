using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdventOfCode.Elves.IOHelpers;

namespace AdventOfCode._2026.Days
{
    internal class Day01
    {
        private readonly IPuzzleInputHelper _puzzleInputHelper;

        public Day01(IPuzzleInputHelper puzzleInputHelper)
        {
            _puzzleInputHelper = puzzleInputHelper;
        }

        public void Part1()
        {
            Console.WriteLine("Here is the Day One - Part One solution:");

            List<string> input = _puzzleInputHelper.GetInputLines("Day01.txt");
            Dictionary<string, int> ids = new Dictionary<string, int>();

            foreach (string code in input)
            {
                if (ids.ContainsKey(code))
                {
                    ids[code]++;
                }
                else
                {
                    ids[code] = 1;
                }
            }

            Console.WriteLine($"Got {ids.Count} distinct IDs");

            var top3 = ids.OrderByDescending(i => i.Value).Take(3);

            Console.WriteLine($"Top 3 is : {String.Join(',', top3)}");

            Console.WriteLine($"Product is : {top3.Aggregate(1.0, (prod, t) => prod = int.Parse(t.Key) * prod)}");

            Console.WriteLine("End of Day One - Part One");
        }
        public void Part2()
        {
            Console.WriteLine("Here is the Day One - Part Two solution:");

            List<string> input = _puzzleInputHelper.GetInputLines("Day01.txt");
            Dictionary<string, int> ids = new Dictionary<string, int>();

            foreach (string code in input)
            {
                if (ids.ContainsKey(code))
                {
                    ids[code]++;
                }
                else
                {
                    ids[code] = 1;
                }
            }

            Console.WriteLine($"Got {ids.Count} distinct IDs");

            var bot3 = ids.OrderBy(i => i.Value).Take(3);

            Console.WriteLine($"Bottom 3 is : {String.Join(',', bot3)}");

            Console.WriteLine($"Product is : {bot3.Aggregate(1.0, (prod, t) => prod = int.Parse(t.Key) * prod)}");

            Console.WriteLine("End of Day One - Part Two");
        }

    }
}
