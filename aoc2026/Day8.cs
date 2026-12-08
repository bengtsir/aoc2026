using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aoc2026
{
    internal class Day8
    {
        char[] GetPasswordChars(string seed, int passwordStart, int passwordLength)
        {
            var password = new char[(passwordStart + passwordLength) * 2];
            for (int i = 0; i < password.Length; i++)
            {
                if (i < seed.Length)
                {
                    password[i] = seed[i];
                }
                else
                {
                    password[i] = ' ';
                }
            }
            var passLen = seed.Length;
            int N = 0;
            while (passLen < passwordStart + passwordLength)
            {
                N++;
                for (int i = 0; i < N; i++)
                {
                    password[passLen + N - i - 1] = password[N - 1 + i];
                }
                passLen += N;
            }
            return password;
        }

        public void Part1()
        {
            var data = File.ReadAllLines(@"data\day8.txt");

            /*
            data = new[]
            {
                "Seed: abcde",
                "Password start: 60",
                "Password length: 8",
            };
            */

            var values = data.Select(s => s.Split(": ")).ToArray();

            var seed = values[0][1];
            var passwordStart = int.Parse(values[1][1]);
            var passwordLength = int.Parse(values[2][1]);

            var password = GetPasswordChars(seed, passwordStart, passwordLength);

            Console.WriteLine($"Answer is {new string(password.Skip(passwordStart-1).Take(passwordLength).ToArray())}");
        }

        private (long, long) GetN(long seedLen, long start, long size)
        {
            long N = 0;
            long passLen = seedLen;
            while (passLen < start + size)
            {
                N++;
                passLen += N;
            }
            return (N, passLen);
        }

        public void Part2()
        {
            var data = File.ReadAllLines(@"data\day8.txt");

            /*
            data = new[]
            {
                "Seed: abcde",
                "Password start: 60",
                "Password length: 8",
            };
            */

            var values = data.Select(s => s.Split(": ")).ToArray();

            var seed = values[0][1];
            var passwordStart = long.Parse(values[1][1]) + 100_000_000_000_000;
            var passwordLength = long.Parse(values[2][1]);

            // Find N
            long N = 0;
            long passLen = 0;
            (N, passLen) = GetN(seed.Length, passwordStart, passwordLength);
            bool bReverse = false;

            Console.WriteLine($"passwordStart = {passwordStart} passwordLength = {passwordLength} N = {N} reverse = {bReverse}");

            while (passLen - N < passwordStart && passLen >= passwordStart + passwordLength)
            {
                var prevN = N - 1;
                var prevLen = passLen - N;
                passwordStart = N + N - (passwordStart - prevLen) - passwordLength;
                bReverse = !bReverse;
                (N, passLen) = GetN(seed.Length, passwordStart, passwordLength);
                Console.WriteLine($"passwordStart = {passwordStart} passwordLength = {passwordLength} N = {N} reverse = {bReverse}");
            }

            // OK, minimized the problem, now do part 1 again

            var passwordChars = GetPasswordChars(seed, (int)passwordStart, (int)passwordLength);

            var password = new string(passwordChars.Skip((int)passwordStart - (bReverse ? 0 : 1)).Take((int)passwordLength).ToArray());
            if (bReverse)
            {
                password = new string(password.Reverse().ToArray());
            }


            Console.WriteLine($"Answer is {password}");
        }

    }
}
