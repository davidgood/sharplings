namespace sharplings._17_interfaces;

public class interfaces4
{
    // TODO: Accept different implementations of the license interface.
    interface ILicensed { string License() => "Default license"; }
    class App : ILicensed { }
    class Tool : ILicensed { }
    static bool Same(App a, App b) => a.License() == b.License();

    public static void Main()
    {
        // Keep these checks intact.
        Check.True(Same(new App(), new Tool()));
    }
}
