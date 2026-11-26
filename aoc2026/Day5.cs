using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aoc2026.Structs;

namespace aoc2026
{
    internal class Day5
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day5.txt");

            long sum = 0;
            int count = 0;

            Console.WriteLine($"Answer is {count}, sum is {sum}");
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day5.txt");

            /*
            data = new[]
            {
                "3-5",
                "10-14",
                "16-20",
                "12-18",
            };
            */

            var values = data.Where(r => r.Contains('-')).Select(r => r.Split('-').Select(Int64.Parse).ToArray()).ToList();


            long sum = 0;

            Console.WriteLine($"Answer is {sum}");
        }

    }
}
