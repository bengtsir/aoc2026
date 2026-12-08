using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day7data
    {
        public string Name;

        public int X;

        public int Y;

        public string[][] Expressions;

        public bool Known = false;

        public Day7data(string name, string[] expression)
        {
            Name = name;
            Expressions = new string[][] { expression };
            Known = false;
            X = -1;
            Y = -1;
        }

        public Day7data(string name)
        {
            Name = name;
            Expressions = new string[][] { };
            Known = false;
            X = -1;
            Y = -1;
        }
    }

    internal class Day7
    {
        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day7.txt");

            Dictionary<string, Day7data> values = new();

            foreach (var d in data.Select(s => s.Split(' ')))
            {
                if (values.ContainsKey(d[0]))
                {
                    values[d[0]].Expressions = [.. values[d[0]].Expressions, d[1..]];
                }
                else
                {
                    values.Add(d[0], new Day7data(d[0], d[1..]));
                }
                if (d[2] == "between")
                {
                    if (!values.ContainsKey(d[3]))
                    {
                        values.Add(d[3], new Day7data(d[3]));
                    }
                    if (!values.ContainsKey(d[5]))
                    {
                        values.Add(d[5], new Day7data(d[5]));
                    }
                }
                else if (d[3] == "from")
                {
                    if (!values.ContainsKey(d[4]))
                    {
                        values.Add(d[4], new Day7data(d[4]));
                    }
                }

            }

            var modified = true;

            while (modified)
            {
                modified = false;
                int nFixed = 0;

                foreach (var v in values.Keys)
                {
                    // Main value is unknown
                    if (!values[v].Known)
                    {
                        foreach (var exp in values[v].Expressions)
                        {
                            if (exp[1] == "at")
                            {
                                values[v].X = int.Parse(exp[2].Split(',')[0]);
                                values[v].Y = int.Parse(exp[2].Split(',')[1]);
                                values[v].Known = true;
                                modified = true;
                                nFixed++;
                            }
                            else if (exp[1] == "between")
                            {
                                if (values[exp[2]].Known && values[exp[4]].Known)
                                {
                                    values[v].X = (values[exp[2]].X + values[exp[4]].X) / 2;
                                    values[v].Y = (values[exp[2]].Y + values[exp[4]].Y) / 2;
                                    values[v].Known = true;
                                    modified = true;
                                    nFixed++;
                                }
                            }
                            else if (exp[2] == "from")
                            {
                                if (values[exp[3]].Known)
                                {
                                    values[v].X = values[exp[3]].X + int.Parse(exp[1].Split(',')[0]);
                                    values[v].Y = values[exp[3]].Y + int.Parse(exp[1].Split(',')[1]);
                                    values[v].Known = true;
                                    modified = true;
                                    nFixed++;
                                }
                            }   
                            else
                            {
                                throw new Exception($"Unknown expression {string.Join(' ', exp)}");
                            }
                        }
                    }
                    // Main value is known, but some of the expressions are not known
                    else
                    {
                        foreach (var exp in values[v].Expressions)
                        {
                            if (exp[1] == "at")
                            {
                                // Nothing to do
                            }
                            else if (exp[1] == "between")
                            {
                                if (!values[exp[2]].Known && values[exp[4]].Known)
                                {
                                    values[exp[2]].X = values[v].X + values[v].X - values[exp[4]].X;
                                    values[exp[2]].Y = values[v].Y + values[v].Y - values[exp[4]].Y;
                                    values[exp[2]].Known = true;
                                    modified = true;
                                    nFixed++;
                                }
                                if (!values[exp[4]].Known && values[exp[2]].Known)
                                {
                                    values[exp[4]].X = values[v].X + values[v].X - values[exp[2]].X;
                                    values[exp[4]].Y = values[v].Y + values[v].Y - values[exp[2]].Y;
                                    values[exp[4]].Known = true;
                                    modified = true;
                                    nFixed++;
                                }
                            }
                            else if (exp[2] == "from")
                            {
                                if (!values[exp[3]].Known)
                                {
                                    values[exp[3]].X = values[v].X - int.Parse(exp[1].Split(',')[0]);
                                    values[exp[3]].Y = values[v].Y - int.Parse(exp[1].Split(',')[1]);
                                    values[exp[3]].Known = true;
                                    modified = true;
                                    nFixed++;
                                }
                            }
                        }
                    }
                }
                Console.WriteLine($"Number of substitutions: {nFixed}");
            }

            foreach (var v in values.Keys)
            {
                Console.WriteLine($"{v} is {(values[v].Known ? "Known" : "Unknown")} at {values[v].X},{values[v].Y}");
                foreach (var exp in values[v].Expressions)
                {
                    var s = "";
                    if (exp[1] == "at")
                    {
                        s = $"at {exp[2]}";
                    }
                    else if (exp[1] == "between")
                    {
                        s = $"between {exp[2]} ({(values[exp[2]].Known ? "Known" : "Unknown")}) and {exp[4]} ({(values[exp[4]].Known ? "Known" : "Unknown")})";
                    }
                    else if (exp[2] == "from")
                    {
                        s = $"from {exp[3]} ({(values[exp[3]].Known ? "Known" : "Unknown")}) by {exp[1]}";
                    }
                    Console.WriteLine($"  Expression: {s}");
                }
            }

            if (!values["SHOVEL"].Known)
            {
                throw new Exception("Shovel is not known");
            }

            Console.WriteLine($"Shovel is at {values["SHOVEL"].X},{values["SHOVEL"].Y}");

            if (!values["X"].Known)
            {
                throw new Exception("X is not known");
            }

            Console.WriteLine($"X is at {values["X"].X},{values["X"].Y}");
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
