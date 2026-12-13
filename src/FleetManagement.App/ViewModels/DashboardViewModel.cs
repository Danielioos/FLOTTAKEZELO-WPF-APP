using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FleetManagement.Core.Models;
using FleetManagement.Core.Services;
using FleetManagement.App.Commands;

namespace FleetManagement.App.ViewModels;

public class DashboardViewModel : INotifyPropertyChanged
{
    private readonly DashboardService _dashboardService;

    private int _totalVehicles;
    private int _activeVehicles;
    private int _vehiclesInMaintenance;
    private decimal _totalMaintenanceCost;
    private decimal _totalFuelCost;
    private decimal _totalFleetCost;
    private decimal _totalFuelLiters;
    private string _statusMessage = string.Empty;

    public DashboardViewModel(DashboardService dashboardService)
    {
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
        UpcomingMaintenance = new ObservableCollection<MaintenanceRecord>();
        RefreshCommand = new RelayCommand(() => LoadDashboard());

        LoadDashboard();
    }

    public ObservableCollection<MaintenanceRecord> UpcomingMaintenance { get; }

    public int TotalVehicles
    {
        get => _totalVehicles;
        set => SetProperty(ref _totalVehicles, value);
    }

    public int ActiveVehicles
    {
        get => _activeVehicles;
        set => SetProperty(ref _activeVehicles, value);
    }

    public int VehiclesInMaintenance
    {
        get => _vehiclesInMaintenance;
        set => SetProperty(ref _vehiclesInMaintenance, value);
    }

    public decimal TotalMaintenanceCost
    {
        get => _totalMaintenanceCost;
        set => SetProperty(ref _totalMaintenanceCost, value);
    }

    public decimal TotalFuelCost
    {
        get => _totalFuelCost;
        set => SetProperty(ref _totalFuelCost, value);
    }

    public decimal TotalFleetCost
    {
        get => _totalFleetCost;
        set => SetProperty(ref _totalFleetCost, value);
    }

    public decimal TotalFuelLiters
    {
        get => _totalFuelLiters;
        set => SetProperty(ref _totalFuelLiters, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand RefreshCommand { get; }

    public void LoadDashboard()
    {
        try
        {
            var summary = _dashboardService.GetDashboardSummary();

            TotalVehicles = summary.TotalVehicles;
            ActiveVehicles = summary.ActiveVehicles;
            VehiclesInMaintenance = summary.VehiclesInMaintenance;
            TotalMaintenanceCost = summary.TotalMaintenanceCost;
            TotalFuelCost = summary.TotalFuelCost;
            TotalFleetCost = summary.TotalFleetCost;
            TotalFuelLiters = summary.TotalFuelLiters;

            UpcomingMaintenance.Clear();
            foreach (var record in summary.UpcomingMaintenance)
            {
                UpcomingMaintenance.Add(record);
            }

            StatusMessage = "Kezdőlapi statisztikák frissítve.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Hiba a kezdőlap betöltésekor: {ex.Message}";
        }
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

