using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpBasics
{
    internal class OperatorsDemo
    {
       static void Main(string[] args)
        {
            Console.WriteLine("Arithmetic Operators");
            int a = 10;
            int b = 10;
            Console.WriteLine(a + b);//20
            int c = 5;
            Console.WriteLine(a - c);//5
            Console.WriteLine(a * b);//100
            Console.WriteLine(a / c);//2
            Console.WriteLine(a % c);//0

            Console.WriteLine("Relational Operators");
            Console.WriteLine(a == b);//true
            Console.WriteLine(a != b);//false

            Console.WriteLine("Logical Operatos");
            Console.WriteLine(a>c && b> c);//true
            Console.WriteLine(a > c || a > b);//true
            Console.WriteLine(!(a > c));//falses

            Console.WriteLine("Assignment Operators");
            int d = a;
            Console.WriteLine($"d={d}");//10
            d += 10;//d=d+10
            Console.WriteLine($"d={d}");
            d -= 5;//d=d-5
            Console.WriteLine($"d={d}");
            d *= 10;
            Console.WriteLine($"d={d}");
            d /= 5;
            Console.WriteLine($"d={d}");
            d %= 3;
            Console.WriteLine($"d={d}");

            Console.WriteLine("Increment and Decrement operators");
            int e = 10;
            Console.WriteLine($"e => {e++}");
            Console.WriteLine($"e => {++e}");
            Console.WriteLine($"e => {e--}");
            Console.WriteLine($"e => {--e}");

            /*
             * Naming Conventions:
             *  CamelCase: used for local variables and method parameters
             *     Example: firstName, lastName, employeeId
             *  PascalCase: used for class names, method names, and properties
             *     Example: FirstName, LastName, EmployeeId
             *  Underscore Prefix: used for private fields
             *      Example: _firstName, _lastName, _employeeId
             *  Interface Naming: interfaces are prefixed with 'I' and then followed by PascalCase
             *      Example: IEmployee, ICustomer, IOrder, IWebDriver
             */

        }
    }
}
