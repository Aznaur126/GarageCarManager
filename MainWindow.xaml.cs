using System.Collections.ObjectModel;
using System.Windows;
using GarageCarManager.Models;
using GarageCarManager.Services;

namespace GarageCarManager;

public partial class MainWindow : Window
{
    private ObservableCollection<Car> _cars;

    public MainWindow()
    {

        InitializeComponent();
        _cars = new ObservableCollection<Car>(CarStorage.Load());
        RefreshGrid();
        Loaded += (s, e) => BrandBox.Focus();
    
    }

    private void RefreshGrid()
    {
        var currentYear = DateTime.Today.Year;
        foreach (var car in _cars)
        {
            car.TaxDisplay = TaxCalculator.Calculate(car, currentYear).ToString("F2") + " ₽";
            car.MaintenanceDisplay = MaintenanceReminder.IsDue(car)
                ? "⚠ " + MaintenanceReminder.GetMessage(car)
                : "OK";
        }
        CarsGrid.ItemsSource = null;
        CarsGrid.ItemsSource = _cars;
    }

    private void AddCar_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(HpBox.Text, out int hp) || hp <= 0)
        {
            MessageBox.Show("Введите корректную мощность двигателя");
            return;
        }
        if (!int.TryParse(MileageBox.Text, out int mileage))
            mileage = 0;

        var car = new Car
        {
            Brand = BrandBox.Text.Trim(),
            Model = ModelBox.Text.Trim(),
            LicensePlate = PlateBox.Text.Trim(),
            HorsePower = hp,
            CurrentMileage = mileage,
            RegistrationDate = DateTime.Today
        };

        _cars.Add(car);
        CarStorage.Save(_cars.ToList());
        RefreshGrid();
        ClearInputs();
    }

    private void DeleteCar_Click(object sender, RoutedEventArgs e)
    {
        if (CarsGrid.SelectedItem is Car car)
        {
            _cars.Remove(car);
            CarStorage.Save(_cars.ToList());
            RefreshGrid();
        }
    }

    private void UpdateMileage_Click(object sender, RoutedEventArgs e)
    {
        if (CarsGrid.SelectedItem is Car car)
        {
            var input = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите новый пробег (км):", "Обновление пробега", car.CurrentMileage.ToString());
            if (int.TryParse(input, out int newMileage))
            {
                car.CurrentMileage = newMileage;
                CarStorage.Save(_cars.ToList());
                RefreshGrid();
            }
        }
    }

    private void MarkMaintenance_Click(object sender, RoutedEventArgs e)
    {
        if (CarsGrid.SelectedItem is Car car)
        {
            car.LastMaintenanceDate = DateTime.Today;
            car.LastMaintenanceMileage = car.CurrentMileage;
            CarStorage.Save(_cars.ToList());
            RefreshGrid();
        }
    }

    private void ClearInputs()
    {
        BrandBox.Clear(); ModelBox.Clear(); PlateBox.Clear();
        HpBox.Clear(); MileageBox.Clear();
        BrandBox.Focus();

    }

    private void BrandBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {

    }
}