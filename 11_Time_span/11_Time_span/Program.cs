//ProgrammingAdvices.com
//Mohammed Abu-Hadhoud

using System;

namespace _11_Time_span
{
    internal class Program
    {

        static void Main(string[] args)
        {

            DateTime dt = new DateTime(2023, 2, 21);

            // Hours, Minutes, Seconds
            TimeSpan ts = new TimeSpan(24,05, 00);
            Console.WriteLine(ts);
            Console.WriteLine(ts.Days);
            Console.WriteLine(ts.Hours);
            Console.WriteLine(ts.Minutes);
            Console.WriteLine(ts.Seconds);

            //this will add time span to the date.
            DateTime newDate = dt.Add(ts);

            Console.WriteLine(newDate);


            Console.ReadKey();

        }
    }
}

