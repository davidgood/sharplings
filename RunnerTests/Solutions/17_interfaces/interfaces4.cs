namespace sharplings._17_interfaces;

public class interfaces4
{
    interface ILicensed { string License() => "Default license"; }
    class App : ILicensed { }
    class Tool : ILicensed { }
    static bool Same(ILicensed a, ILicensed b) => a.License() == b.License();

    public static void Main()
    {
        // Keep these checks intact.
        Check.True(Same(new App(), new Tool()));
    }
}
