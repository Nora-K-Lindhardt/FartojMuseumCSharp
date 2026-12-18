
public class Museum
{
    private List<Vehicle> vehicles = new List<Vehicle>();

    public void AddVehicle(Vehicle vehicle)
    {
        vehicles.Add(vehicle);
    }

    public void UseAllVehicles()
    {
        foreach (Vehicle vehicle in vehicles)
        {
            vehicle.Use();
        }
    }
}
