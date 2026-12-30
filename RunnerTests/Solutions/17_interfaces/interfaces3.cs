namespace sharplings._17_interfaces;

public class interfaces3
{
    interface ILicensed { string License() => "Default license"; }
    class App : ILicensed { }
    class Tool : ILicensed { }

    public static void Main()
    {
        ILicensed a = new App(), b = new Tool();

        // Keep these checks intact.
        Check.Equal("Default license", a.License());
        Check.Equal(a.License(), b.License());
    }
}
