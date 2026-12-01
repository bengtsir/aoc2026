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

            long sum = 0;

            var values = data.Select(v => Convert.ToInt64(v)).ToArray();

            var d = new Dictionary<long, long>();

            foreach (var v in values)
            {
                if (!d.ContainsKey(v))
                {
                    d.Add(v, 1);
                }
                else
                {
                    d[v]++;
                }
            }

            var l = d.Select(kv => new[] { kv.Key, kv.Value }).ToList();
            l.Sort(static (a, b) => -a[1].CompareTo(b[1]));

            sum = l[0][0] * l[1][0] * l[2][0];

            Console.WriteLine($"Answer is {sum}");
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day1.txt");

            long sum = 0;

            var values = data.Select(v => Convert.ToInt64(v)).ToArray();

            var d = new Dictionary<long, long>();

            foreach (var v in values)
            {
                if (!d.ContainsKey(v))
                {
                    d.Add(v, 1);
                }
                else
                {
                    d[v]++;
                }
            }

            var l = d.Select(kv => new[] { kv.Key, kv.Value }).ToList();
            l.Sort(static (a, b) => a[1].CompareTo(b[1]));

            sum = l[0][0] * l[1][0] * l[2][0];

            Console.WriteLine($"Answer is {sum}");
        }

    }
}
