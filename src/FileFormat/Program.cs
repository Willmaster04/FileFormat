using FileFormat.IO;
using FileFormat.Format;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine($"Hello, World! {DateTimeOffset.Now}");

        var format = new Format();
        format.myInt = 456;
        var serialisedFormat = format.Serialise();
        Console.WriteLine($"Serialised: {serialisedFormat}");

        Format.WriteToFile("test1", format);
        var readFormat = Format.ReadFromFile("test1");

        Console.WriteLine($"Deserialised myInt: {readFormat.myInt}");
    }
}
