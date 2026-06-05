namespace CSharpBasics
{
    /*
     * 1. Local Variables: These variables are declared inside a method or a block of code
     *      and are only accessible within that method or block. They are created when the method is 
     *      called and destroyed when the method exits.
     *      
     * 2. Instance Variables: These variables are declared inside a class but outside of methods 
     *      and are associated with an instance of the class. They are created when an object of the 
     *      class is instantiated and destroyed when the object is garbage collected.
     *      
     * 3. Static Variables: These variables are declared inside a class but outside any method and 
     *      are shared among all instances of the class. They are created when the class is loaded 
     *      and destroyed when the program ends.
     *      
     * 4. Constants: These variables are declared with the 'const' keyword and their value cannot be 
     *      changed after they are initialized. They are also shared among all instances of the class.
     *      
     * 5. Readonly Variables: These variables are declared with the 'readonly' keyword and can only be 
     *      assigned a value during declaration or in a constructor. They cannot be modified after that.
     *      
     * 6. Parameters: These variables are declared in the method signature and are used to pass values 
     *      to the method when it is called. They are created when the method is called and destroyed 
     *      when the method exits.
     * 
     * Note:    Static variables and methods cannot be accessed through an instance of the class,
     *          they can only be accessed through the class name. 
     *          Instance variables and methods can be accessed through an instance of the class.
     * 
     */
    internal class VariableTypesAndScope
    {
        int a = 10; // This is an instance variable
        static int b = 20; // This is a static variable
        const int c = 30; // This is a constant variable. Value cannot be changed after initialization.
        readonly int d = 40; // This is a readonly variable. Value can only be assigned during declaration or in a constructor.
       
        public VariableTypesAndScope()
        {
            d = 60; // Assigning value to readonly variable in constructor
        }
        public void MethodWithLocalVariable()
        {
            int localVariable = 10; // This is a local variable
            Console.WriteLine($"Local Variable: {localVariable}");
        }

        public static void Main(string[] args)
        {
            VariableTypesAndScope variableTypesAndScope = new VariableTypesAndScope();
            variableTypesAndScope.MethodWithLocalVariable();
            Console.WriteLine($"Instance Variable: {variableTypesAndScope.a}");
            Console.WriteLine($"Static Variable: {b}");
            Console.WriteLine($"Constant Variable: {c}");
            //variableTypesAndScope.d = 50; // This will cause a compile-time error because 'd' is a readonly variable and cannot be modified after initialization.
            variableTypesAndScope.MethodWithParameters(100, "Hello");
        }

        public void MethodWithParameters(int parameter1, string parameter2)
        {
            Console.WriteLine($"Parameter 1: {parameter1}");
            Console.WriteLine($"Parameter 2: {parameter2}");
        }
    }
}
