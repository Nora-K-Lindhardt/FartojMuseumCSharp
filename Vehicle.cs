public abstract class Vehicle
{
    public string Name { get; private set; }

    public Engine Engine { get; private set; }

    public Vehicle(string name, Engine engine)
    {
        Name = name;
        Engine = engine;
    }

    public abstract void Use();
}