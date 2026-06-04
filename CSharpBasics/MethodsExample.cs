namespace CSharpBasics
{
    public class MethodsExample
    {
        public static void Main(string[] args)
        {
            MethodsExample method = new MethodsExample();
            method.ADD(10,20);

            int c = 50;
            Console.WriteLine("Value of c before call by value: " + c);
            method.CallByValue(c);
            Console.WriteLine("Value of c after call by value: " + c);
            Console.WriteLine("Value of c before call by reference: " + c);
            method.CallByReference(ref c);
            Console.WriteLine("Value of c after call by reference: " + c);
        }
        public void ADD(int a, int b)
        {
            int sum = a + b;
            Console.WriteLine("Sum is: " + sum);
            Console.WriteLine("Multiplication value is: " + Multiply(a, b));
        }

        public int Multiply(int a, int b)
        {
            return a * b;
        }
        /*
         * Solid Principle: A Solid principle is a set of design principles for writing maintainable and scalable code.
         */

        public void CallByValue(int a)
        {
            a = 100;
        }

        public void CallByReference(ref int a)
        {
            a = 100;
        }
    }


}
