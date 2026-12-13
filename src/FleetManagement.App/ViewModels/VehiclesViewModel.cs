using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using FleetManagement.App.Commands;
using FleetManagement.Core.Models;
using FleetManagement.Core.Repositories;
using FleetManagement.Core.Services;

namespace FleetManagement.App.ViewModels;

public class VehiclesViewModel : INotifyPropertyChanged
{
    private readonly VehicleRepository _vehicleRepository;
    private Vehicle? _selectedVehicle;
    private string _searchText = string.Empty;
    private string _licensePlate = string.Empty;
    private string _brand = string.Empty;
    private string _model = string.Empty;
    private string _yearText = string.Empty;
    private string _fuelType = "Benzin";
    private string _currentMileageText = "0";
    private string _status = "Aktív";
    private string _message = string.Empty;

    public VehiclesViewModel(VehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
        LoadVehiclesCommand = new RelayCommand(LoadVehicles);
        SearchVehiclesCommand = new RelayCommand(SearchVehicles);
        ClearSearchCommand = new RelayCommand(ClearSearch);
        NewVehicleCommand = new RelayCommand(ClearForm);
        SaveVehicleCommand = new RelayCommand(SaveVehicle);
        DeleteVehicleCommand = new RelayCommand(DeleteVehicle, () => SelectedVehicle != null);
        LoadVehicles();
    }

    public ObservableCollection<Vehicle> Vehicles { get; } = new();
    public IReadOnlyList<string> StatusOptions { get; } = new[] { "Aktív", "Szervizben", "Inaktív" };
    public IReadOnlyList<string> FuelTypeOptions { get; } = new[] { "Benzin", "Dízel", "Hibrid", "Elektromos", "LPG" };

    public RelayCommand LoadVehiclesCommand { get; }
    public RelayCommand SearchVehiclesCommand { get; }
    public RelayCommand ClearSearchCommand { get; }
    public RelayCommand NewVehicleCommand { get; }
    public RelayCommand SaveVehicleCommand { get; }
    public RelayCommand DeleteVehicleCommand { get; }

    public Vehicle? SelectedVehicle
    {
        get => _selectedVehicle;
        set
        {
            _selectedVehicle = value;
            OnPropertyChanged();
            DeleteVehicleCommand.Refresh();
            if (value != null)
            {
                LicensePlate = value.LicensePlate;
                Brand = value.Brand;
                Model = value.Model;
                YearText = value.Year.ToString();
                FuelType = value.FuelType;
                CurrentMileageText = value.CurrentMileage.ToString();
                Status = value.Status;
                Message = "A kiválasztott jármű adatai szerkeszthetők.";
            }
        }
    }

    public string SearchText { get => _searchText; set { _searchText = value; OnPropertyChanged(); } }
    public string LicensePlate { get => _licensePlate; set { _licensePlate = value; OnPropertyChanged(); } }
    public string Brand { get => _brand; set { _brand = value; OnPropertyChanged(); } }
    public string Model { get => _model; set { _model = value; OnPropertyChanged(); } }
    public string YearText { get => _yearText; set { _yearText = value; OnPropertyChanged(); } }
    public string FuelType { get => _fuelType; set { _fuelType = value; OnPropertyChanged(); } }
    public string CurrentMileageText { get => _currentMileageText; set { _currentMileageText = value; OnPropertyChanged(); } }
    public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }
    public string Message { get => _message; set { _message = value; OnPropertyChanged(); } }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void LoadVehicles()
    {
        try
        {
            Vehicles.Clear();
            foreach (var vehicle in _vehicleRepository.GetAll())
            {
                Vehicles.Add(vehicle);
            }
            Message = $"Betöltve: {Vehicles.Count} jármű.";
        }
        catch (Exception ex)
        {
            Message = "Nem sikerült betölteni a járműveket: " + ex.Message;
        }
    }

    private void SearchVehicles()
    {
        try
        {
            Vehicles.Clear();
            foreach (var vehicle in _vehicleRepository.Search(SearchText))
            {
                Vehicles.Add(vehicle);
            }
            Message = $"Találatok száma: {Vehicles.Count} jármű.";
        }
        catch (Exception ex)
        {
            Message = "Nem sikerült a keresés: " + ex.Message;
        }
    }

    private void ClearSearch()
    {
        SearchText = string.Empty;
        LoadVehicles();
    }

    private void ClearForm()
    {
        SelectedVehicle = null;
        LicensePlate = string.Empty;
        Brand = string.Empty;
        Model = string.Empty;
        YearText = string.Empty;
        FuelType = "Benzin";
        CurrentMileageText = "0";
        Status = "Aktív";
        Message = "Új jármű adatait adhatod meg.";
    }

    private void SaveVehicle()
    {
        if (!int.TryParse(YearText.Trim(), out var year) || year < 1950 || year > 2100)
        {
            Message = "Az évjárat 1950 és 2100 közötti egész szám legyen.";
            return;
        }

        if (!int.TryParse(CurrentMileageText.Trim(), out var mileage) || mileage < 0)
        {
            Message = "A kilométeróra-állás nem negatív egész szám legyen.";
            return;
        }

        var validationError = VehicleRules.Validate(
            LicensePlate,
            Brand,
            Model,
            year,
            FuelType,
            mileage,
            Status);

        if (validationError is not null)
        {
            Message = validationError;
            return;
        }

        var vehicle = new Vehicle
        {
            VehicleId = SelectedVehicle?.VehicleId ?? 0,
            LicensePlate = LicensePlate.Trim().ToUpperInvariant(),
            Brand = Brand.Trim(),
            Model = Model.Trim(),
            Year = year,
            FuelType = FuelType.Trim(),
            CurrentMileage = mileage,
            Status = Status
        };

        try
        {
            if (SelectedVehicle == null)
            {
                _vehicleRepository.Add(vehicle);
            }
            else
            {
                _vehicleRepository.Update(vehicle);
            }

            LoadVehicles();
            ClearForm();
            Message = "A jármű adatai mentve.";
        }
        catch (Exception ex)
        {
            Message = "Nem sikerült menteni (ellenőrizd, nem foglalt-e a rendszám): " + ex.Message;
        }
    }

    private void DeleteVehicle()
    {
        if (SelectedVehicle == null) return;

        try
        {
            _vehicleRepository.Delete(SelectedVehicle.VehicleId);
            ClearForm();
            LoadVehicles();
            Message = "A jármű törölve.";
        }
        catch (Exception ex)
        {
            Message = "A jármű nem törölhető (valószínűleg kiosztás, szerviz vagy tankolás tartozik hozzá): " + ex.Message;
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
