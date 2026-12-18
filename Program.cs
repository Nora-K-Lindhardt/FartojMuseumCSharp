Museum museum = new Museum();

Engine engine = new Engine();

Tank tank = new Tank("Tiger Tank", engine);

museum.AddVehicle(tank);

tank.Engine.Start();

museum.UseAllVehicles();