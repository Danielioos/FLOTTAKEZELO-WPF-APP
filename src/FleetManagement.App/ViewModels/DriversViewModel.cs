using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using FleetManagement.App.Commands;
using FleetManagement.Core.Models;
using FleetManagement.Core.Repositories;
using FleetManagement.Core.Services;

namespace FleetManagement.App.ViewModels;

public class DriversViewModel : INotifyPropertyChanged
{
    private readonly DriverRepository _driverRepository;
    private Driver? _selectedDriver;
    private string _name = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;
    private string _licenseNumber = string.Empty;
    private string _message = string.Empty;
    private string _searchText = string.Empty;

    public DriversViewModel(DriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
        LoadDriversCommand = new RelayCommand(LoadDrivers);
        SearchDriversCommand = new RelayCommand(SearchDrivers);
        ClearSearchCommand = new RelayCommand(ClearSearch);
        NewDriverCommand = new RelayCommand(ClearForm);
        SaveDriverCommand = new RelayCommand(SaveDriver);
        DeleteDriverCommand = new RelayCommand(DeleteDriver, () => SelectedDriver != null);
        LoadDrivers();
    }

    public ObservableCollection<Driver> Drivers { get; } = new();
    public RelayCommand LoadDriversCommand { get; }
    public RelayCommand SearchDriversCommand { get; }
    public RelayCommand ClearSearchCommand { get; }
    public RelayCommand NewDriverCommand { get; }
    public RelayCommand SaveDriverCommand { get; }
    public RelayCommand DeleteDriverCommand { get; }

    public Driver? SelectedDriver
    {
        get => _selectedDriver;
        set
        {
            _selectedDriver = value;
            OnPropertyChanged();
            DeleteDriverCommand.Refresh();
            if (value != null)
            {
                Name = value.Name;
                Phone = value.Phone ?? string.Empty;
                Email = value.Email ?? string.Empty;
                LicenseNumber = value.LicenseNumber;
                Message = "A kiválasztott sofőr adatai szerkeszthetők.";
            }
        }
    }

    public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
    public string Phone { get => _phone; set { _phone = value; OnPropertyChanged(); } }
    public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
    public string LicenseNumber { get => _licenseNumber; set { _licenseNumber = value; OnPropertyChanged(); } }
    public string Message { get => _message; set { _message = value; OnPropertyChanged(); } }
    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void LoadDrivers()
    {
        try
        {
            Drivers.Clear();
            foreach (var driver in _driverRepository.GetAll()) Drivers.Add(driver);
            Message = $"Betöltve: {Drivers.Count} sofőr.";
        }
        catch (Exception ex) { Message = "Nem sikerült betölteni a sofőröket: " + ex.Message; }
    }

    private void SearchDrivers()
    {
        try
        {
            Drivers.Clear();
            foreach (var driver in _driverRepository.Search(SearchText)) Drivers.Add(driver);
            Message = $"Találatok száma: {Drivers.Count} sofőr.";
        }
        catch (Exception ex) { Message = "Nem sikerült a keresés: " + ex.Message; }
    }

    private void ClearSearch()
    {
        SearchText = string.Empty;
        LoadDrivers();
    }

    private void ClearForm()
    {
        SelectedDriver = null;
        Name = Phone = Email = LicenseNumber = string.Empty;
        Message = "Új sofőr adatait adhatod meg.";
    }

    private void SaveDriver()
    {
        var validationError = DriverRules.Validate(Name, LicenseNumber, Phone, Email);
        if (validationError is not null)
        {
            Message = validationError;
            return;
        }

        var driver = new Driver
        {
            DriverId = SelectedDriver?.DriverId ?? 0,
            Name = Name.Trim(),
            Phone = string.IsNullOrWhiteSpace(Phone) ? null : Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(Email) ? null : Email.Trim(),
            LicenseNumber = LicenseNumber.Trim()
        };

        try
        {
            if (SelectedDriver == null) _driverRepository.Add(driver);
            else _driverRepository.Update(driver);
            LoadDrivers();
            ClearForm();
            Message = "A sofőr adatai mentve.";
        }
        catch (Exception ex) { Message = "Nem sikerült menteni. Ellenőrizd az adatokat: " + ex.Message; }
    }

    private void DeleteDriver()
    {
        if (SelectedDriver == null) return;
        try
        {
            _driverRepository.Delete(SelectedDriver.DriverId);
            ClearForm();
            LoadDrivers();
            Message = "A sofőr törölve.";
        }
        catch (Exception ex) { Message = "A sofőr nem törölhető. Lehet, hogy kiosztás tartozik hozzá. " + ex.Message; }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
