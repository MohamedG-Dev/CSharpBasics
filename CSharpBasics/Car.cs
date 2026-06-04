namespace CSharpBasics
{
    internal class Car
    {
        string Color;
        string Brand;

        public void Accelerate()
        {
            Console.WriteLine("The car is accelerating");
        }

        public void Break()
        {
            Console.WriteLine("The car is applying the brakes");
        }

        static void Main(string[] args)
        {
            Car myCar = new Car();
            myCar.Color = "Red";
            myCar.Brand = "Toyota";
            Console.WriteLine("My car is a " + myCar.Color + " " + myCar.Brand);
            myCar.Accelerate();
            myCar.Break();
        }
    }
}
