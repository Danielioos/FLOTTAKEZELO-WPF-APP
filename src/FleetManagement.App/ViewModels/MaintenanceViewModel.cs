using FleetManagement.App.Commands;
using FleetManagement.Core.Models;
using FleetManagement.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FleetManagement.App.ViewModels;

public class MaintenanceViewModel : INotifyPropertyChanged
{
    private readonly MaintenanceRepository _maintenanceRepository;
    private readonly VehicleRepository _vehicleRepository;

    private MaintenanceRecord? _selectedRecord;
    private Vehicle? _selectedVehicle;
    private DateTime _serviceDate = DateTime.Today;
    private string _description = string.Empty;
    private decimal _cost;
    private int _mileageAtService;
    private string _statusMessage = string.Empty;

    public MaintenanceViewModel(MaintenanceRepository maintenanceRepository, VehicleRepository vehicleRepository)
    {
        _maintenanceRepository = maintenanceRepository ?? throw new ArgumentNullException(nameof(maintenanceRepository));
        _vehicleRepository = vehicleRepository ?? throw new ArgumentNullException(nameof(vehicleRepository));

        MaintenanceRecords = new ObservableCollection<MaintenanceRecord>();
        Vehicles = new ObservableCollection<Vehicle>();
        LoadCommand = new RelayCommand(() => LoadRecords());
        SaveCommand = new RelayCommand(SaveRecord, CanSaveRecord);
        DeleteCommand = new RelayCommand(DeleteSelectedRecord, () => SelectedRecord is not null);
        ClearFormCommand = new RelayCommand(ClearForm);

        LoadRecords();
    }

    public ObservableCollection<MaintenanceRecord> MaintenanceRecords { get; }
    public ObservableCollection<Vehicle> Vehicles { get; }

    public MaintenanceRecord? SelectedRecord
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
                    ServiceDate = value.ServiceDate;
                    Description = value.Description;
                    Cost = value.Cost;
                    MileageAtService = value.MileageAtService;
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

    public DateTime ServiceDate
    {
        get => _serviceDate;
        set => SetProperty(ref _serviceDate, value);
    }

    public string Description
    {
        get => _description;
        set
        {
            if (SetProperty(ref _description, value)) SaveCommand.Refresh();
        }
    }

    public decimal Cost
    {
        get => _cost;
        set
        {
            if (SetProperty(ref _cost, value)) SaveCommand.Refresh();
        }
    }

    public int MileageAtService
    {
        get => _mileageAtService;
        set
        {
            if (SetProperty(ref _mileageAtService, value)) SaveCommand.Refresh();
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
            MaintenanceRecords.Clear();
            Vehicles.Clear();
            foreach (var vehicle in _vehicleRepository.GetAll()) Vehicles.Add(vehicle);
            var items = _maintenanceRepository.GetAllMaintenanceRecords();
            foreach (var item in items)
            {
                MaintenanceRecords.Add(item);
            }

            StatusMessage = items.Count == 0
                ? "Nincs rögzített szervizesemény."
                : $"Betöltve: {items.Count} szervizesemény.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Hiba a szervizek betöltésekor: {ex.Message}";
        }
    }

    private bool CanSaveRecord()
    {
        return SelectedVehicle is not null && !string.IsNullOrWhiteSpace(Description) && Cost >= 0m && MileageAtService >= 0;
    }

    private void SaveRecord()
    {
        try
        {
            if (!CanSaveRecord())
            {
                StatusMessage = "Kérjük, töltsd ki érvényesen a kötelező mezőket (jármű, leírás, nemnegatív költség és km-állás).";
                return;
            }

            var successMessage = string.Empty;
            if (SelectedRecord is null)
            {
                var newRecord = new MaintenanceRecord
                {
                    VehicleId = SelectedVehicle!.VehicleId,
                    ServiceDate = ServiceDate,
                    Description = Description.Trim(),
                    Cost = Cost,
                    MileageAtService = MileageAtService
                };

                _maintenanceRepository.AddMaintenanceRecord(newRecord);
                successMessage = "Új szervizesemény sikeresen rögzítve.";
            }
            else
            {
                SelectedRecord.VehicleId = SelectedVehicle!.VehicleId;
                SelectedRecord.ServiceDate = ServiceDate;
                SelectedRecord.Description = Description.Trim();
                SelectedRecord.Cost = Cost;
                SelectedRecord.MileageAtService = MileageAtService;

                _maintenanceRepository.UpdateMaintenanceRecord(SelectedRecord);
                successMessage = "Szervizesemény sikeresen módosítva.";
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
            _maintenanceRepository.DeleteMaintenanceRecord(SelectedRecord.MaintenanceId);
            LoadRecords();
            ClearForm();
            StatusMessage = "Szervizesemény törölve.";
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
        ServiceDate = DateTime.Today;
        Description = string.Empty;
        Cost = 0m;
        MileageAtService = 0;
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
