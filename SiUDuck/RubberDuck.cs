// 1. Rubber Duck: Squeaks and cannot fly
public class RubberDuck : Duck 
{
    public RubberDuck() 
    {
        FlyBehavior = new FlyNoWay();
        QuackBehavior = new Squeak();
    }

    public override void Display() 
    {
        Console.WriteLine("I'm a yellow rubber duckie!");
    }
}
