using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpBasics
{
    internal class ControlFlowStatemets
    {
        static void Main(string[] args)
        {
            /// Control Flow Statements: If, If-else, If-else-if, Switch,
            ///     Ternary operator, Loops (for, while, do-while), Foreach

            //If-else statement
            Random random = new Random();
            int num = random.Next(20);//0-19
            Console.WriteLine(num);
            if (num > 10)
            {
                Console.WriteLine($"{num} is greater than 10");
            }
            else if (num == 10)
            {
                Console.WriteLine($"{num} is equal to 10");
            }
            else
            {
                Console.WriteLine($"{num} is less than 10");
            }

            //Switch statement
            num = random.Next(1, 5);//1-5
            switch (num)
            {
                case 1:
                    Console.WriteLine("One");
                    break;
                case 2:
                    Console.WriteLine("Two");
                    break;
                case 3:
                    Console.WriteLine("Three");
                    break;
                case 4:
                    Console.WriteLine("Four");
                    break;
                default:
                    Console.WriteLine("Five");
                    break;
            }

            //While loop
            int a = 1;
            while (a <= 5)
            {
                Console.WriteLine(a);
                a++;
            }

            //Do-while loop
            int b = 1;
            do
            {
                Console.WriteLine(b);
                b++;
            } while (b <= 5);

            //For loop
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

            //Nested Loops
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }

            //Jump statements: break, continue, return, goto

            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    break;//exit the loop
                }
                Console.WriteLine(i);
            }

            for (int i = 1; i <= 10; i++)
            {
                if (i % 2 == 0)
                {
                    continue;//skip the current iteration
                }
                Console.WriteLine(i);
            }

        }
    }
}
