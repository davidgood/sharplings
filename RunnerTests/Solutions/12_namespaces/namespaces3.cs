namespace sharplings._12_namespaces;

using static System.DateTimeOffset;
public class namespaces3
{
    public static void Main()
    {
        Console.WriteLine((UtcNow - UnixEpoch).TotalSeconds);
    }
}
