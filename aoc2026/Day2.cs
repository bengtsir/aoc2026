using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day2
    {
        internal static Dictionary<char, int> PointValues = new()
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };

        internal static int Dist(char a, char b)
        {
            if (a == b) return 6;

            return ((PointValues[b] + 6 - PointValues[a]) % 6);
        }

        public void Part1(string param = null)
        {
            var data = File.ReadAllLines(@"data\day2.txt");

            /*
            var data = new[]
            {
                "obbvb",
                "roygbv",
                "vbgyor",
                "vvvvvv"
            };
            */

            if (param != null)
            {
                data = new[] { param };
            }


            long sum = 0;

            for (int row = 0; row < data.Length; row++)
            {
                sum = Dist('r', data[row][0]);
                for (int i = 1; i < data[row].Length; i++)
                {
                    sum += Dist(data[row][i - 1], data[row][i]);
                }
                if (data[row].Length < 40)
                {
                    Console.WriteLine($"For row {data[row]}, answer is {sum}");
                }
                else
                {
                    Console.WriteLine($"Row: {data[row]}\nAnswer is {sum}");
                }
                sum = 0;
            }
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day2.txt");

            /*
            var data = new[]
            {
                "rybryb",
                "vrvbvg",
                "groovyyoyo",
                "roygbvroygbvroygbv"
            };
            */

            long sum = 0;

            for (int row = 0; row < data.Length; row++)
            {
                var currentLetter = 'r';
                var lettersLeft = new[] {'r','o','y','g','b','v'};
                var pointList = data[row].ToList();
                StringBuilder sb = new StringBuilder(data[row].Length + 10);

                while (pointList.Count > 0)
                {
                    pointList = [.. pointList.OrderByDescending(x => Dist(currentLetter, x))];
                    var nextLetter = pointList.First();
                    while (pointList.Count > 0 && pointList.First() == nextLetter)
                    {
                        sb.Append(nextLetter);
                        pointList.RemoveAt(0);
                    }
                    currentLetter = nextLetter;
                }

                Part1(sb.ToString());
            }
        }

    }
}
