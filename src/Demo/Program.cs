using FileFormat.Format;
using Demo.WVector;

public class Program
{
    public static void Main()
    {
        var vector1 = new WVector(1, 2);
        var vector2 = new WVector(4, 5);

        var result = vector1 + vector2;

        var vectorFile = new Format
        {
            x = result.X,
            y = result.Y
        };

        vectorFile.WriteToFile("vector_file.ff");
        var deserializedVectorFile = Format.ReadFromFile("vector_file.ff");
        Console.WriteLine($"Deserialized Vector: x = {deserializedVectorFile.x}, y = {deserializedVectorFile.y}");
    }
}
