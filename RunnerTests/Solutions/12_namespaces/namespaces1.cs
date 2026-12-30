namespace sharplings._12_namespaces;

public class namespaces1
{
    static class Kitchen
    {
        public static void MakeSausage() => Console.WriteLine("Sausage!");
    }

    public static void Main()
    {
        Kitchen.MakeSausage();
    }
}
