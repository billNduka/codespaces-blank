using System;

public abstract class Duck 
{
    // C# auto-implemented properties for Strategy components
    public IFlyBehavior FlyBehavior { get; set; }
    public IQuackBehavior QuackBehavior { get; set; }

    public abstract void Display();

    public void PerformFly() 
    {
        FlyBehavior.Fly();
    }

    public void PerformQuack() 
    {
        QuackBehavior.Quack();
    }

    public void Swim() 
    {
        Console.WriteLine("All ducks float, even decoys!");
    }
}

