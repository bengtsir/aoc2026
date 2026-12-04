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
        private int MinPeriod(char[] values)
        {
            for (int period = 1; period < values.Length; period++)
            {
                bool valid = true;
                for (int ofs = 0; ofs < period; ofs++)
                {
                    char c = values[ofs];
                    int pos = ofs + period;
                    while (pos < values.Length)
                    {
                        if (c != '?' && values[pos] != '?' && c != values[pos])
                        {
                            valid = false;
                            break;
                        }
                        if (c == '?')
                        {
                            c = values[pos];
                        }
                        pos += period;
                    }
                }
                if (valid)
                {
                    return period;
                }
            }
            return values.Length;
        }

        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day4.txt");

            /*
            data =
            [
                "rgbrgbrgbr",
                "?rv",
                "o??v???y",
                "??bg?v??",
                "??b?????",
                "???",
            ];
            */

            var values = data.Select(l => l.ToArray()).ToArray();

            long sum = 0;

            for (var i = 0; i < values.Length; i++)
            {
                var period = MinPeriod(values[i]);
                Console.WriteLine($"Sum for {data[i]} is {period}");
                sum += period;
            }

            Console.WriteLine($"Answer is {sum}");
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day4.txt");

            /*
            data =
            [
                "rro??",
                "?g",
                "?g???",
                "??r?????",
                "??g?",
                "??",
                "yy?v?o",
                "???v",
                "b?g??",
                "?y??v?or",
                "????r?o",
                "??",
                "?????",
                "?r??v?r",
            ];
            */

            var values = data.Select(l => l.ToArray()).SelectMany(x => x).ToArray();

            long sum = 0;

            var period = MinPeriod(values);
            Console.WriteLine($"Sum for {new string(values)} is {period}");
            sum += period;

            Console.WriteLine($"Answer is {sum}");
        }

    }
}
