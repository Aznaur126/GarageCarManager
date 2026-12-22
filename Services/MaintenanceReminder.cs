using GarageCarManager.Models;

namespace GarageCarManager.Services;

public static class MaintenanceReminder
{
    public static bool IsDue(Car car)
    {
        if (car.LastMaintenanceDate == null) return true;

        bool byDate = (DateTime.Today - car.LastMaintenanceDate.Value).Days > 365;
        bool byMileage = car.LastMaintenanceMileage.HasValue &&
                         (car.CurrentMileage - car.LastMaintenanceMileage.Value) > 10000;

        return byDate || byMileage;
    }

    public static string GetMessage(Car car)
    {
        if (car.LastMaintenanceDate == null)
            return "ТО не выполнялось ни разу";

        var days = (DateTime.Today - car.LastMaintenanceDate.Value).Days;
        var km = car.LastMaintenanceMileage.HasValue
            ? car.CurrentMileage - car.LastMaintenanceMileage.Value
            : 0;

        return $"С последнего ТО прошло {days} дней, пробег {km} км";
    }
}
