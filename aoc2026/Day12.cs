using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace aoc2025
{
    internal class Day12
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day12.txt");

            int count = 0;


            Console.WriteLine($"Answer is {count}");
        }


        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day12.txt");

            /*
            data = new[]
            {
                "AAAAAA",
                "AAABBA",
                "AAABBA",
                "ABBAAA",
                "ABBAAA",
                "AAAAAA",
            };
            */


            Int64 sum = 0;


            Console.WriteLine($"Answer is {sum}");
        }

    }
}
