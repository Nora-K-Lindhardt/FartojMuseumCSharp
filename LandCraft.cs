public class LandCraft : Vehicle
{
    public LandCraft(string name, Engine engine) : base(name, engine)
    {
    }

    public override void Use()
    {
        Console.WriteLine($"{Name} is moving on land.");
    }
}