using System;

namespace SharpMethods
{
    class Program
    {
        static void CarPosition(string car1, string car2, string car3)
        {
            Console.WriteLine("The First Car is: " + car1);
            Console.WriteLine("The Second Car is: " + car2);
            Console.WriteLine("The Third Car is: " + car3);
        }
        static void Main(string[] args)
        {
            CarPosition(car3: "BMW", car1: "Honda", car2: "Ferrai");
        }
    }
}