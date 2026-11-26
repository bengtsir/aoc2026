using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day1
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day1.txt");

            int count = 0;


            Console.WriteLine($"Answer is {count}");
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day1.txt");

            /*
            data = new[]
            {
                "L99",
                "R49", // 99 - 0
                "R1", // 0 - 1
                "R0", // 0 - 2
                "L0", // 0 - 3
                "R1", // 1 - 3
                "L1", // 0 - 4
                "R101", // 1 - 5
                "R200", // 1 - 7
                "L100", // 1 - 8
                "L1", // 0 - 9
                "R100", // 0 - 10
                "L200", // 0 - 12
                "R90", // 90 - 12
                "L95", // 95 - 13
            };
            */

            int count = 0;

            Console.WriteLine($"Answer is {count}");
        }

    }
}
