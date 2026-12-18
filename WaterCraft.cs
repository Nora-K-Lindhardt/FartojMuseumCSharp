public class WaterCraft : Vehicle
{
    public WaterCraft(string name, Engine engine) : base(name, engine)
    {
    }

    public override void Use()
    {
        Console.WriteLine($"{Name} is sailing on water.");
    }
}