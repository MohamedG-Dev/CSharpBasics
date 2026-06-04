namespace CSharpBasics
{
    internal class Arrays1D2D3D
    {
        static void Main(string[] arg)
        {
            int[] numbers = new int[5];
            numbers[0] = 1;
            numbers[1] = 2;
            numbers[2] = 3;
            numbers[3] = 4;
            numbers[4] = 5;
            Console.WriteLine($"Length of numbers array: {numbers.Length}");
            Console.WriteLine(string.Join(",",numbers));//print array elements //output: 1,2,3,4,5
            Console.WriteLine("Printing values using for loop");
            for(int i=0;i<numbers.Length;i++)
            {
                Console.WriteLine(numbers[i]);
            }

            Console.WriteLine("Printing numbers using foreach loop");
            foreach(int i in numbers)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Printing numbers in reverse order using for loop");
            for(int i = numbers.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(numbers[i]);
            }
            //Another way of initializing an array
            string[] names = { "John", "Jane", "Doe", "Kevin", "Smith" };
            Console.WriteLine(string.Join(",", names));//John,Jane,Doe,Kevin,Smith

            //2D array - Multidimensional array
            Console.WriteLine("2D array - Multidimensional array");
            int[,] newArr= new int[2,3];
            newArr[0,0] = 11;
            newArr[0,1] = 12;
            newArr[0,2] = 13;
            newArr[1,0] = 21;
            newArr[1,1] = 22;
            newArr[1,2] = 23;
            Console.WriteLine(newArr[0, 2]);//13
            Console.WriteLine(newArr.GetLength(0));//2
            Console.WriteLine(newArr.GetLength(1));//3
            for(int i = 0; i < newArr.GetLength(0); i++) 
            {
                for(int j = 0; j < newArr.GetLength(1); j++) 
                {
                    Console.Write(newArr[i, j]+" ");
                }
                Console.WriteLine();
            }

            //3D array
            Console.WriteLine("3D array");
            Random random = new Random();
            int[,,] arr3D = new int[2, 3, 4];
            for(int i = 0; i < arr3D.GetLength(0); i++)
            {
                for(int j = 0; j < arr3D.GetLength(1); j++)
                {
                    for(int k = 0; k < arr3D.GetLength(2); k++)
                    {
                        arr3D[i, j, k] = random.Next(1, 101);//random number between 1 and 100
                        Console.Write(arr3D[i, j, k] + " ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }
}
