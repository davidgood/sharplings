namespace sharplings._12_namespaces;

public class namespaces1
{
    // TODO: Expose the method to its caller.
    static class Kitchen
    {
        private static void MakeSausage() => Console.WriteLine("Sausage!");
    }

    public static void Main()
    {
        Kitchen.MakeSausage();
    }
}
