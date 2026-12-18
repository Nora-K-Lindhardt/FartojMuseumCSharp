public class AirCraft : Vehicle
{
    public AirCraft(string name, Engine engine) : base(name, engine)
    {
    }

    public override void Use()
    {
        Console.WriteLine($"{Name} is flying.");
    }
}