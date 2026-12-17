
public class Engine
{
    public bool IsRunning { get; private set; }

    public void Start()
    {
        IsRunning = true;
        Console.WriteLine("Engine started.");
    }

    public void Stop()
    {
        IsRunning = false;
        Console.WriteLine("Engine stopped.");
    }
}
