public class RedheadDuck : Duck 
{
    public RedheadDuck() 
    {
        FlyBehavior = new FlyWithWings();
        QuackBehavior = new QuackBehavior(); // Matches the normal 'Quack' class
    }

    public override void Display() 
    {
        Console.WriteLine("I'm a beautiful Redhead duck.");
    }
}