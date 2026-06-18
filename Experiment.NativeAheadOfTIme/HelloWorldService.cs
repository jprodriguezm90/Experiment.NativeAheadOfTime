internal sealed class HelloWorldService(IGreetingFormatter formatter)
{
    public void DoIt()
    {
        Console.WriteLine(formatter.Format("Hello, World!"));
    }
}