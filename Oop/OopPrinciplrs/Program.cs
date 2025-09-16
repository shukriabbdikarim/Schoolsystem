using System;
using System.Collections.Generic;

namespace Oopprinciples
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("== ARV (Innheritance) ==");
            Vehicle myVehicle = new Vehicle();
            myVehicle.Start();

            Car car = new Car();
            car.Start(); // Arv: Carärver start() från Vehicle
            car.Honk(); //Egen metod i Car
        }
    }
}






