using mobile;

class Program
{
    static void Main()
    {
        IMobile mobile = new Samsung();

        mobile.Call();
        mobile.Camera();
    }
}