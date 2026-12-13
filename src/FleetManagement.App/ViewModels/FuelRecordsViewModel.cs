using FleetManagement.App.Commands;
using FleetManagement.Core.Models;
using FleetManagement.Core.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FleetManagement.App.ViewModels;

public class FuelRecordsViewModel : INotifyPropertyChanged
{
    private readonly FuelRepository _fuelRepository;
    private readonly VehicleRepository _vehicleRepository;

    private FuelRecord? _selectedRecord;
    private Vehicle? _selectedVehicle;
    private DateTime _fuelDate = DateTime.Today;
    private decimal _liters;
    private decimal _pricePerLiter;
    private decimal _totalCost;
    private int _mileageAtFueling;
    private string _statusMessage = string.Empty;

    public FuelRecordsViewModel(FuelRepository fuelRepository, VehicleRepository vehicleRepository)
    {
        _fuelRepository = fuelRepository ?? throw new ArgumentNullException(nameof(fuelRepository));
        _vehicleRepository = vehicleRepository ?? throw new ArgumentNullException(nameof(vehicleRepository));

        FuelRecords = new ObservableCollection<FuelRecord>();
        Vehicles = new ObservableCollection<Vehicle>();
        LoadCommand = new RelayCommand(LoadRecords);
        SaveCommand = new RelayCommand(SaveRecord, CanSaveRecord);
        DeleteCommand = new RelayCommand(DeleteSelectedRecord, () => SelectedRecord is not null);
        ClearFormCommand = new RelayCommand(ClearForm);

        LoadRecords();
    }

    public ObservableCollection<FuelRecord> FuelRecords { get; }
    public ObservableCollection<Vehicle> Vehicles { get; }

    public FuelRecord? SelectedRecord
    {
        get => _selectedRecord;
        set
        {
            if (SetProperty(ref _selectedRecord, value))
            {
                DeleteCommand.Refresh();
                SaveCommand.Refresh();

                if (value is not null)
                {
                    SelectedVehicle = Vehicles.FirstOrDefault(vehicle => vehicle.VehicleId == value.VehicleId);
                    FuelDate = value.FuelDate;
                    Liters = value.Liters;
                    PricePerLiter = value.PricePerLiter;
                    MileageAtFueling = value.MileageAtFueling;
                }
            }
        }
    }

    public Vehicle? SelectedVehicle
    {
        get => _selectedVehicle;
        set
        {
            if (SetProperty(ref _selectedVehicle, value)) SaveCommand.Refresh();
        }
    }

    public DateTime FuelDate
    {
        get => _fuelDate;
        set => SetProperty(ref _fuelDate, value);
    }

    public decimal Liters
    {
        get => _liters;
        set
        {
            if (SetProperty(ref _liters, value))
            {
                TotalCost = FuelRecord.CalculateTotalCost(_liters, _pricePerLiter);
                SaveCommand.Refresh();
            }
        }
    }

    public decimal PricePerLiter
    {
        get => _pricePerLiter;
        set
        {
            if (SetProperty(ref _pricePerLiter, value))
            {
                TotalCost = FuelRecord.CalculateTotalCost(_liters, _pricePerLiter);
                SaveCommand.Refresh();
            }
        }
    }

    public decimal TotalCost
    {
        get => _totalCost;
        private set => SetProperty(ref _totalCost, value);
    }

    public int MileageAtFueling
    {
        get => _mileageAtFueling;
        set
        {
            if (SetProperty(ref _mileageAtFueling, value)) SaveCommand.Refresh();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public RelayCommand LoadCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand ClearFormCommand { get; }

    public void LoadRecords()
    {
        try
        {
            FuelRecords.Clear();
            Vehicles.Clear();
            foreach (var vehicle in _vehicleRepository.GetAll()) Vehicles.Add(vehicle);
            var items = _fuelRepository.GetAllFuelRecords();
            foreach (var item in items)
            {
                FuelRecords.Add(item);
            }

            StatusMessage = items.Count == 0
                ? "Nincs rögzített tankolás."
                : $"Betöltve: {items.Count} tankolási rekord.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Hiba a tankolások betöltésekor: {ex.Message}";
        }
    }

    private bool CanSaveRecord()
    {
        return SelectedVehicle is not null && Liters > 0m && PricePerLiter >= 0m && TotalCost >= 0m && MileageAtFueling >= 0;
    }

    private void SaveRecord()
    {
        try
        {
            if (!CanSaveRecord())
            {
                StatusMessage = "Kérjük, ellenőrizd a tankolás adatait (jármű, mennyiség > 0, nemnegatív egységár és km-állás).";
                return;
            }

            var finalCost = FuelRecord.CalculateTotalCost(Liters, PricePerLiter);
            var successMessage = string.Empty;

            if (SelectedRecord is null)
            {
                var newRecord = new FuelRecord
                {
                    VehicleId = SelectedVehicle!.VehicleId,
                    FuelDate = FuelDate,
                    Liters = Liters,
                    PricePerLiter = PricePerLiter,
                    TotalCost = finalCost,
                    MileageAtFueling = MileageAtFueling
                };

                _fuelRepository.AddFuelRecord(newRecord);
                successMessage = "Új tankolás sikeresen rögzítve.";
            }
            else
            {
                SelectedRecord.VehicleId = SelectedVehicle!.VehicleId;
                SelectedRecord.FuelDate = FuelDate;
                SelectedRecord.Liters = Liters;
                SelectedRecord.PricePerLiter = PricePerLiter;
                SelectedRecord.TotalCost = finalCost;
                SelectedRecord.MileageAtFueling = MileageAtFueling;

                _fuelRepository.UpdateFuelRecord(SelectedRecord);
                successMessage = "Tankolási rekord sikeresen módosítva.";
            }

            LoadRecords();
            ClearForm();
            StatusMessage = successMessage;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Mentési hiba: {ex.Message}";
        }
    }

    private void DeleteSelectedRecord()
    {
        if (SelectedRecord is null)
        {
            return;
        }

        try
        {
            _fuelRepository.DeleteFuelRecord(SelectedRecord.FuelRecordId);
            LoadRecords();
            ClearForm();
            StatusMessage = "Tankolási rekord törölve.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Törlési hiba: {ex.Message}";
        }
    }

    private void ClearForm()
    {
        SelectedRecord = null;
        SelectedVehicle = null;
        FuelDate = DateTime.Today;
        Liters = 0m;
        PricePerLiter = 0m;
        TotalCost = 0m;
        MileageAtFueling = 0;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
