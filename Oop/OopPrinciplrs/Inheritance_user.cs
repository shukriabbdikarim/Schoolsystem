using System;

namespace Oopprinciples;

public class Vehicle
{
    public void Start()
    {
        Console.WriteLine("Fordonet startar");
    }
}
public class Car : Vehicle
{
    public void Honk()
    {
        Console.WriteLine("Bilen tutar!");
    }
}

