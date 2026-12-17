
Engine engine = new Engine();

Console.WriteLine($"Initial status: {engine.IsRunning}");

engine.Start();
Console.WriteLine($"Current status: {engine.IsRunning}");

engine.Stop();
Console.WriteLine($"Current status: {engine.IsRunning}");
