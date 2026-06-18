internal sealed class ShoutingGreetingFormatter : IGreetingFormatter
{
    public string Format(string message)
    {
        return $"{message.ToUpperInvariant()}";
    }
}