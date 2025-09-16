using System;

namespace Oopprinciples
{ 
//Abstraktion; gemensamgränssnitt
public abstract class paymentMethod
{
    public abstract void Pay(decimal amount);
}

    public class CreditCard : paymentMethod
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"Betalar {amount} med kreditkort.");
    }
}
    public class PayPal : paymentMethod
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"Betalar {amount} kr med PayPal.");
    }
}
}

