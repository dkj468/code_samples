Console.WriteLine("Hello World");

Base x = new Base();
Base y = new Derived();

x.DoSomething();
y.DoSomething();

Console.ReadLine();

public class Base
{
    public void DoSomething()
    {
        Console.WriteLine($"Doing from {this.GetType().Name}");
    }
}

public class Derived : Base
{
    public void DoMore()
    {
        Console.WriteLine($"Doing from {this.GetType().Name}");
    }
}