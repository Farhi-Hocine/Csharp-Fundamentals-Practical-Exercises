
//ProgrammingAdvices.com
//Mohammed Abu-Hadhoud

using System;

namespace _19_Casting_enums
{
    internal class Program
    {

        enum WeekDays
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }

        static void Main(string[] args)
        {

            Console.WriteLine(WeekDays.Friday); //output: Friday 
            int day = (int)WeekDays.Friday; // enum to int conversion
            Console.WriteLine(day); //output: 4 

            var wd = (WeekDays)5; // int to enum conversion
            Console.WriteLine(wd);//output: Saturday 

            short Day = (short)WeekDays.Sunday;
            Console.WriteLine(Day);
            WeekDays WD = (WeekDays)2;
            Console.WriteLine(WD);

            Console.ReadKey();

        }
    }
}

