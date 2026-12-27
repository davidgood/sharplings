namespace sharplings._15_traits;

public class Interfaces3
{
    // TODO: Supply the default implementation on the interface.
    interface ILicensed { string License(); }
    class App : ILicensed { }
    class Tool : ILicensed { }

    public static void Main()
    {
        ILicensed a = new App(), b = new Tool();

        // Keep these checks intact.
        if (!(a.License() == "Default license" && b.License() == a.License()))
            throw new Exception("Check failed: a.License() == \"Default license\" && b.License() == a.License()");
    }
}
