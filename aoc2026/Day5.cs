using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading.Tasks;
using aoc2026.Structs;

namespace aoc2026
{
    internal class Day5
    {
        private IEnumerable<string> GetPieces(string input)
        {
            int p = 0;
            while ((p = input.IndexOf('[', p)) >= 0)
            {
                var p2 = input.IndexOf(']', p);
                if (p2 < 0)
                    yield break;

                yield return input.Substring(p + 1, p2 - p - 1);
                p = p2 + 1;
            }
        }

        long Modify(long input, string button)
        {
            long ret = 0;

            if (button == "oct")
            {
                int pos = 1;
                while (input > 0)
                {
                    ret += ((input & 7) * pos);
                    pos *= 10;
                    input >>= 3;
                }
                return ret;
            }
            else if (button == "bksp")
            {
                return input / 10;
            }
            else if (button[0] == '*')
            {
                int mult = Int32.Parse(button.Substring(1));
                return input * mult;
            }
            else if (button[0] == '/')
            {
                int div = Int32.Parse(button.Substring(1));
                return input / div;

            }
            else if (button.Length >= 4 && button[1] == '-' && button[2] == '>')
            {
                ret = 0;
                int from = button[0] - '0';
                int to = button[3] - '0';
                int pos = 1;

                if (input == 0 && from == 0)
                {
                    return to;
                }
                while (input > 0)
                {
                    int digit = (int)(input % 10);
                    if (digit == from)
                    {
                        digit = to;
                    }
                    ret += (digit * pos);
                    pos *= 10;
                    input /= 10;
                }
                return ret;
            }
            else if (button.Length == 1 && button[0] >= '0' && button[0] <= '9')
            {
                int digit = button[0] - '0';
                return input * 10 + digit;
            }

            throw new Exception($"Unknown button {button}");
        }


        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day5.txt");

            /*
            data = new[]
            {
                "[9] [*9] [/2] [1->9] [oct] [bksp]"
            };
            */

            string[] buttons = [.. GetPieces(data[0])];

            Dictionary<long, string> reachable = new Dictionary<long, string>();

            reachable[0] = "";

            // Len 1

            foreach (var b in buttons)
            {
                long v = Modify(0, b);
                if (!reachable.ContainsKey(v))
                {
                    reachable[v] = $"[{b}]";
                }
            }

            // Len 2
            foreach (var b in buttons)
            {
                long v1 = Modify(0, b);
                foreach (var b2 in buttons)
                {
                    long v2 = Modify(v1, b2);
                    if (!reachable.ContainsKey(v2))
                    {
                        reachable[v2] = $"[{b}][{b2}]";
                    }
                }
            }

            // Len 3
            foreach (var b in buttons)
            {
                long v1 = Modify(0, b);
                foreach (var b2 in buttons)
                {
                    long v2 = Modify(v1, b2);
                    foreach (var b3 in buttons)
                    {
                        long v3 = Modify(v2, b3);
                        if (!reachable.ContainsKey(v3))
                        {
                            reachable[v3] = $"[{b}][{b2}][{b3}]";
                        }
                    }
                }
            }

            long sum = reachable.Keys.Sum();

            Console.WriteLine($"Answer is {sum}");

            /*
            long[] k = reachable.Keys.OrderBy(x => x).ToArray();

            foreach (var v in k)
            {
                Console.WriteLine($"{v} = {reachable[v]}");
            }
            */
        }

        private bool Dive(Dictionary<long, string> reachable, string[] buttons, long input)
        {
            bool added = false;

            if (input >= 10000)
            {
                return false;
            }

            if (reachable.ContainsKey(input))
            {
                return false;
            }

            reachable[input] = null; // Don't care about the path, just the reachable numbers

            foreach (var b in buttons)
            {
                added |= Dive(reachable, buttons, Modify(input, b));
            }

            return added;
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day5.txt");

            /*
            data = new[]
            {
                "[9] [*9] [/2] [1->9] [oct] [bksp]"
            };
            */

            string[] buttons = [.. GetPieces(data[0])];

            Dictionary<long, string> reachable = new Dictionary<long, string>();

            Dive(reachable, buttons, 0);


            long sum = reachable.Keys.Sum();

            Console.WriteLine($"Answer is {sum}");
        }

    }
}
