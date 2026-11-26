using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day6
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day6.txt");

            var values = data.Take(4).Select(r =>
                r.Split(new []{' '}, StringSplitOptions.RemoveEmptyEntries).Select(v => Convert.ToInt64(v)).ToArray()).ToArray();
            

            long sum = 0;

            Console.WriteLine($"Answer is {sum}");
        }


        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day6.txt");

            /*
            data = new[]
            {
                "0   0     0  0 ",
                "123 328  51 64 ",
                " 45 64  387 23 ",
                "  6 98  215 314",
                "*   +   *   +  "
            };
            */

            long sum = 0;


            Console.WriteLine($"Answer is {sum}");
        }

    }
}
