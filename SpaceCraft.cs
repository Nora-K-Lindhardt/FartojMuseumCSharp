public class SpaceCraft : Vehicle
{
    public SpaceCraft(string name, Engine engine) : base(name, engine)
    {
    }

    public override void Use()
    {
        Console.WriteLine($"{Name} is traveling in space.");
    }
}