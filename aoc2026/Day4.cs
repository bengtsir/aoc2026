using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day4
    {
        public void Part1()
        {
            var data = ArrayMethods.AddBorder(1, 'X', File.ReadAllLines(@"data\day4.txt")).ToArray();

            long count = 0;

            Console.WriteLine($"Answer is {count}");
        }

        public void Part2()
        {
            var data = ArrayMethods.AddBorder(1, 'X', File.ReadAllLines(@"data\day4.txt")).Select(r => r.Select(c => c).ToArray()).ToArray();

            long count = 0;

            Console.WriteLine($"Answer is {count}");
        }

    }
}
