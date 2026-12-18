public class Tank : LandCraft
{
    public Tank(string name, Engine engine) : base(name, engine)
    {
    }

    public override void Use()
    {
        if (Engine.IsRunning)
        {
            Console.WriteLine($"{Name} is moving.");
        }
        else
        {
            Console.WriteLine($"{Name} cannot move because its engine is off.");
        }
    }
}
