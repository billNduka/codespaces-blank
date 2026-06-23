public class MallardDuck : Duck 
{
    public MallardDuck() 
    {
        // Set the default behaviors for a Mallard Duck
        QuackBehavior = new QuackBehavior();
        FlyBehavior = new FlyWithWings();
    }

    public override void Display() 
    {
        Console.WriteLine("I'm a real Mallard duck");
    }
}