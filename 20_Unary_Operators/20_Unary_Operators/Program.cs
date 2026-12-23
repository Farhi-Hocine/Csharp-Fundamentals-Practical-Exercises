
//ProgrammingAdvices.com
//Mohammed Abu-Hadhoud

using System;

namespace _20_Unary_Operators
{
    internal class Program
    {

        static void Main(string[] args)
        {

            int number = 10, result;
            bool flag = true;

            result = +number;
            Console.WriteLine("+number = " + result);

            result = -number;
            Console.WriteLine("-number = " + result);
            // Pre-increment: increase number by 1 first, then assign the new value to result
            result = ++number;

            // Print the value stored in result after the pre-increment
            Console.WriteLine("++number = " + result);

            // Pre-decrement: decrease number by 1 first, then assign the new value to result
            result = --number;

            // Print the value stored in result after the pre-decrement
            Console.WriteLine("--number = " + result);

            // Logical NOT: reverse the boolean value of flag (true becomes false, false becomes true)
            Console.WriteLine("!flag = " + (!flag));

            // Post-increment: print the current value of number first, then increase it by 1
            Console.WriteLine((number++));

            // Print number again to show that it was incremented after the previous line
            Console.WriteLine((number));

            // Pre-increment: increase number by 1 first, then print the new value
            Console.WriteLine((++number));

            // Print number again to confirm the new value
            Console.WriteLine((number));
            Console.ReadKey();

        }
    }
}

