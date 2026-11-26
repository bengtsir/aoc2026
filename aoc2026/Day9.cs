using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day9
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day9.txt");

            /*
            data = new[]
            {
                "7,1",
                "11,1",
                "11,7",
                "9,7",
                "9,5",
                "2,5",
                "2,3",
                "7,3",
            };
            */

            var values = data.Select(r => r.Split((',')).Select(Int64.Parse).ToArray()).ToArray();

            long max = 0;



            Console.WriteLine($"Answer is {max}");
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day9.txt");

            /*
            data = new[]
            {
                "7,1",
                "11,1",
                "11,7",
                "9,7",
                "9,5",
                "2,5",
                "2,3",
                "7,3",
            };
            */

            var values = data.Select(r => r.Split((',')).Select(Int64.Parse).ToArray()).ToArray();


            long max = 0;



            Console.WriteLine($"Answer is {max}");
        }

    }
}
