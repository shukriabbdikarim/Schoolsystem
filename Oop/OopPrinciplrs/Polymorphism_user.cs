using System;

namespace Ooppriciples;

public abstract class  Shape
{
    public abstract void Draw();

}
public class Circle : Shape
{
    public override void Draw()
    {

        {
            Console.WriteLine("Ritar en cirkel");
        }
    }
    public class Square : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Ritar en fyrkant");
        }
    }

}

