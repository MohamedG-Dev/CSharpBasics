using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpBasics
{
    internal class StringDemo
    {
        static void Main(string[] args)
        {
            /*
             * string is a class and also a keyword
             */
            string s = "Hello World";
            Console.WriteLine(s);
            String s1 = "John Doe";
            Console.WriteLine(s1);
            String s2 = new string("How are you?");
            Console.WriteLine(s2);
            string s3 = "way";
            string s4 = "2";
            string s5 = "automation";
            Console.WriteLine(s3 + s4 + s5);
            Console.WriteLine(s3 + 10 + 20 + s4 + s5 + 30);

        }
    }
}
