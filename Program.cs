public class Program
{
    public static void Main(string[] args)
    {
        //Create an object of the derived class
        Car myCar = new Car();

        //Access Members inherited from the base class
        myCar.Brand = "Ford";
        myCar.Honk(); // Call method from base class

        //Access members specific to the derived class
        myCar.Model = "Mustang";

        Console.WriteLine($"Car Details: {myCar.Brand} {myCar.Model}");

    }
}
