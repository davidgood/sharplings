namespace sharplings._15_traits;

public class Interfaces4
{
    // TODO: Accept different implementations of the license interface.
    interface ILicensed { string License() => "Default license"; }
    class App : ILicensed { }
    class Tool : ILicensed { }
    static bool Same(App a, App b) => a.License() == b.License();

    public static void Main()
    {


        // Keep these checks intact.
        if (!(Same(new App(), new Tool())))
            throw new Exception("Check failed: Same(new App(), new Tool())");
    }
}
