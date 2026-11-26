using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day7
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day7.txt");

            var values = ArrayMethods.AddBorder(1, '.', data).Select(r => r.Select(c => c).ToArray()).ToArray();

            Int64 sum = 0;

            Console.WriteLine($"Answer is {sum}");
        }


        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day7.txt");

            var values = ArrayMethods.AddBorder(1, '.', data).Select(r => r.Select(c => c).ToArray()).ToArray();

            Int64 sum = 0;

            Console.WriteLine($"Answer is {sum}");
        }

    }
}
