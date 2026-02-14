namespace Delegates.Demo;

public class SomeClass
{
    private SomeClass() {}

    public Action<int>? CustomDel { get; private set;}

    public void Invoke(int id)=> CustomDel?.Invoke(id);

    public SomeClass AssignMethod(Action<int> method)
    {
        CustomDel += method;
        return this;
    }

    public static SomeClass Instance => new();

     public static void SomeClassStaticMethod(int c)
    {
        Console.WriteLine($"This is a static method in SomeClass.{c}");
    }
    public void SomeClassInstanceMethod(int c)
    {
        Console.WriteLine($"This is an instance method in SomeClass.{c}");
    }
}