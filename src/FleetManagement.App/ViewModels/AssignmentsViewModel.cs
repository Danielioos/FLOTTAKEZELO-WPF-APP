using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using FleetManagement.App.Commands;
using FleetManagement.Core.Models;
using FleetManagement.Core.Repositories;
using FleetManagement.Core.Services;

namespace FleetManagement.App.ViewModels;

public class AssignmentsViewModel : INotifyPropertyChanged
{
    private readonly AssignmentRepository _assignmentRepository;
    private VehicleOption? _selectedVehicle;
    private Driver? _selectedDriver;
    private Assignment? _selectedAssignment;
    private DateTime _startDate = DateTime.Today;
    private string _message = string.Empty;

    public AssignmentsViewModel(AssignmentRepository assignmentRepository)
    {
        _assignmentRepository = assignmentRepository;
        LoadCommand = new RelayCommand(LoadData);
        CreateCommand = new RelayCommand(CreateAssignment, () => SelectedVehicle != null && SelectedDriver != null);
        CloseCommand = new RelayCommand(CloseAssignment, () => SelectedAssignment is { EndDate: null });
        LoadData();
    }

    public ObservableCollection<Assignment> Assignments { get; } = new();
    public ObservableCollection<VehicleOption> AvailableVehicles { get; } = new();
    public ObservableCollection<Driver> AvailableDrivers { get; } = new();
    public RelayCommand LoadCommand { get; }
    public RelayCommand CreateCommand { get; }
    public RelayCommand CloseCommand { get; }

    public VehicleOption? SelectedVehicle { get => _selectedVehicle; set { _selectedVehicle = value; OnPropertyChanged(); CreateCommand.Refresh(); } }
    public Driver? SelectedDriver { get => _selectedDriver; set { _selectedDriver = value; OnPropertyChanged(); CreateCommand.Refresh(); } }
    public Assignment? SelectedAssignment { get => _selectedAssignment; set { _selectedAssignment = value; OnPropertyChanged(); CloseCommand.Refresh(); } }
    public DateTime StartDate { get => _startDate; set { _startDate = value; OnPropertyChanged(); } }
    public string Message { get => _message; set { _message = value; OnPropertyChanged(); } }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void LoadData()
    {
        try
        {
            Assignments.Clear();
            foreach (var item in _assignmentRepository.GetActive()) Assignments.Add(item);
            AvailableVehicles.Clear();
            foreach (var item in _assignmentRepository.GetAvailableVehicles()) AvailableVehicles.Add(item);
            AvailableDrivers.Clear();
            foreach (var item in _assignmentRepository.GetAvailableDrivers()) AvailableDrivers.Add(item);
            Message = "Az aktív kiosztások és a szabad járművek, sofőrök betöltve.";
        }
        catch (Exception ex) { Message = "Nem sikerült betölteni az adatokat: " + ex.Message; }
    }

    private void CreateAssignment()
    {
        if (SelectedVehicle == null || SelectedDriver == null)
        {
            Message = "Válassz ki egy szabad járművet és egy szabad sofőrt.";
            return;
        }
        var validationError = AssignmentRules.ValidateCreate(
            SelectedVehicle.VehicleId,
            SelectedDriver.DriverId);
        if (validationError is not null)
        {
            Message = validationError;
            return;
        }
        try
        {
            _assignmentRepository.Add(SelectedVehicle.VehicleId, SelectedDriver.DriverId, StartDate);
            SelectedVehicle = null;
            SelectedDriver = null;
            LoadData();
            Message = "A járműkiosztás létrejött.";
        }
        catch (Exception ex) { Message = "Nem sikerült létrehozni a kiosztást: " + ex.Message; }
    }

    private void CloseAssignment()
    {
        if (SelectedAssignment == null || SelectedAssignment.EndDate != null) return;
        var endDate = DateTime.Today;
        var validationError = AssignmentRules.ValidateDateRange(SelectedAssignment.StartDate, endDate);
        if (validationError is not null)
        {
            Message = validationError;
            return;
        }
        try
        {
            if (!_assignmentRepository.Close(SelectedAssignment.AssignmentId, SelectedAssignment.StartDate, endDate))
            {
                Message = "A kiosztást már lezárták, vagy nem található. Frissítsd a listát.";
                LoadData();
                return;
            }
            SelectedAssignment = null;
            LoadData();
            Message = "A kiosztás lezárva.";
        }
        catch (Exception ex) { Message = "Nem sikerült lezárni a kiosztást: " + ex.Message; }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
