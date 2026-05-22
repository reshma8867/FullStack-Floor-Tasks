namespace vehilce
{
    public class Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Vehicle Started");
        }
    }

    public class Car : Vehicle
    {
        public void Music()
        {
            Console.WriteLine("Music Playing");
        }
    }
}
