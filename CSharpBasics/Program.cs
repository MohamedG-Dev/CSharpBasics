//using OpenQA.Selenium.Chrome;
//using System.Diagnostics;

//Console.WriteLine("Hello, World!");
//Console.WriteLine("Csharp programming!");

//ChromeDriver driver = new ChromeDriver();
//driver.Url = "https://www.google.com";
//Console.WriteLine("Title: " + driver.Title);
//Debug.WriteLine("Ttitle: " + driver.Title);
//driver.Quit();

/*
 * Data Types and Variables
 * There are 4 types of data types in C#:
 * 1. Reference Types: These types store references to the actual data. 
 *      Examples include classes, interfaces, arrays, and delegates.
 * 2. Value or Built -in Types: These types store the actual data.
 *      Examples include int, long, float, double, char, bool, and struct.
 * 3. Pointer Types: These types store memory addresses of other variables.
 *      Examples * include pointers to value types and reference types,
 *              &.      Note: Pointer types are only available in unsafe code blocks.
 * 4. Nullable Types: Nullable types allow variables to be assigned a null value.
 *          
 *      
 */

//Value Types
/*int age = 30;
Console.WriteLine(age);

long value = 123456789135792468L;
Console.WriteLine(value);

float f = 3.14f;
Console.WriteLine(f);

double d = 3.1415926535897932384626433832795;
Console.WriteLine(d);

char ch = 'a';
Console.WriteLine(ch);

string name = "John Doe";
Console.WriteLine(name);

bool isCSharpFun = true;
Console.WriteLine(isCSharpFun);

uint unsignedInt = 1234567890;//unsigned integer, can only store positive values and zero
Console.WriteLine(unsignedInt);

ulong unsignedLong = 12345678901234567890UL;//unsigned long, can only store positive values and zero
Console.WriteLine(unsignedLong);

short unsignedShort = 1003;
Console.WriteLine(unsignedShort);
ushort unsignedShort2 = 65535;
Console.WriteLine(unsignedShort2);

byte b = 255;//byte, can only store values from 0 to 255
Console.WriteLine(b);

sbyte sb=-128;//sbyte, can store values from -128 to 127
Console.WriteLine(sb);//sbyte is also called as signed byte.

var something = 121;
Console.WriteLine(something);
//something = "abc";//throws errror because the type of variable is int and we are trying to assign a string value to it.

dynamic newSomething = 1211;
Console.WriteLine(newSomething);
newSomething = "abc";//no error because dynamic type can store any type of value.
Console.WriteLine(newSomething);

Console.WriteLine("Hello {0}, you are {1} years old", name, age);
Console.WriteLine($"Hello {name}, you are {age} years old");

Console.WriteLine("Enter your age: ");
int newAge = Convert.ToInt32(Console.ReadLine());
//Console.ReadLine() -> reads the input from the user and returns it as a string
//. Convert.ToInt32() - > converts the string to an integer.
Console.WriteLine("your new age is: " + newAge);
*/