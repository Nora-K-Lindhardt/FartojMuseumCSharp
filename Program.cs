
Museum museum = new Museum();

Tank tank = new Tank("Test Tank", new Engine());

museum.AddVehicle(tank);

tank.Engine.Start();

museum.UseAllVehicles();
