using System;

namespace _9461_PadovanSequence
{
    internal class Program
    {
        static Dictionary<Int64, Int64> d = new Dictionary<Int64, Int64>();
        static void Main(string[] args)
        {
            Int32 t = Int32.Parse(Console.ReadLine());

            for(Int32 i = 0; i < t; i++)
            {
                Int32 n = Int32.Parse(Console.ReadLine());

                Console.WriteLine(P(n));
            }
        }

        static Int64 P(Int32 n)
        {
            if(d.ContainsKey(n))
                return d[n];

            if(n <= 3)
            {
                d[n] = 1;
                return d[n];
            }

            else
            {
                d[n] = P(n - 2) + P(n - 3);
            }
            return d[n];
        }
    }
}
