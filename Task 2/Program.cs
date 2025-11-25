using System;
using System.Runtime.ConstrainedExecution;

class Program
{
    static void Main(string[] args)
    {
        // Creating object of Car
        Car car = new Car();
        car.Brand = "BMW";
        car.Speed = 1000;
        car.Seats = 4;

        // Creating object of Motorcycle
        Motorcycle bike = new Motorcycle();
        bike.Brand = "RN 15";
        bike.Speed = 300;
        bike.HandleType = "Sport";

        // Demonstrating code reusability from Vehicle class
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}