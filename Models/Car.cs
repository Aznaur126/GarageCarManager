namespace GarageCarManager.Models;

public class Car
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string LicensePlate { get; set; } = "";
    public int HorsePower { get; set; }
    public DateTime RegistrationDate { get; set; } = DateTime.Today;
    public int CurrentMileage { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public int? LastMaintenanceMileage { get; set; }

    public string TaxDisplay { get; set; } = "";
    public string MaintenanceDisplay { get; set; } = "";
}