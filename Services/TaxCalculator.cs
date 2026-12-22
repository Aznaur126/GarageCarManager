using GarageCarManager.Models;

namespace GarageCarManager.Services;

public static class TaxCalculator
{
    public static decimal Calculate(Car car, int taxYear)
    {
        var start = car.RegistrationDate > new DateTime(taxYear, 1, 1)
            ? car.RegistrationDate
            : new DateTime(taxYear, 1, 1);
        var end = new DateTime(taxYear, 12, 31);

        if (start > end) return 0;

        int months = ((end.Year - start.Year) * 12) + end.Month - start.Month + 1;
        months = Math.Min(months, 12);

        decimal rate = car.HorsePower switch
        {
            <= 100 => 2.5m,
            <= 150 => 3.5m,
            <= 200 => 5m,
            <= 250 => 7.5m,
            _ => 15m
        };

        return car.HorsePower * rate * months / 12m;
    }
}