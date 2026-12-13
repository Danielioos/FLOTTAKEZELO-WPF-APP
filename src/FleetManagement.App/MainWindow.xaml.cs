using System.Windows;
using FleetManagement.App.ViewModels;
using FleetManagement.Core.Data;
using FleetManagement.Core.Repositories;
using FleetManagement.Core.Services;
using FleetManagement.App.Views;

namespace FleetManagement.App;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        var connectionFactory = new DbConnectionFactory();
        var connectionString = connectionFactory.ConnectionString;
        _viewModel = new MainWindowViewModel(
            new VehiclesViewModel(new VehicleRepository(connectionFactory)),
            new DriversViewModel(new DriverRepository(connectionFactory)),
            new AssignmentsViewModel(new AssignmentRepository(connectionFactory)),
            new DashboardViewModel(new DashboardService(connectionString)),
            new MaintenanceViewModel(new MaintenanceRepository(connectionString), new VehicleRepository(connectionFactory)),
            new FuelRecordsViewModel(new FuelRepository(connectionString), new VehicleRepository(connectionFactory)));
        DataContext = _viewModel;
        ShowDashboard();
    }

    private void DashboardButton_Click(object sender, RoutedEventArgs e) => ShowDashboard();
    private void VehiclesButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new VehiclesView { DataContext = _viewModel.Vehicles };
    private void DriversButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new DriversView { DataContext = _viewModel.Drivers };
    private void AssignmentsButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new AssignmentsView { DataContext = _viewModel.Assignments };
    private void MaintenanceButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new MaintenanceView { DataContext = _viewModel.Maintenance };
    private void FuelRecordsButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new FuelRecordsView { DataContext = _viewModel.FuelRecords };

    private void ShowDashboard()
    {
        _viewModel.Dashboard.LoadDashboard();
        MainContent.Content = new DashboardView { DataContext = _viewModel.Dashboard };
    }
}

public class MainWindowViewModel
{
    public MainWindowViewModel(
        VehiclesViewModel vehicles,
        DriversViewModel drivers,
        AssignmentsViewModel assignments,
        DashboardViewModel dashboard,
        MaintenanceViewModel maintenance,
        FuelRecordsViewModel fuelRecords)
    {
        Vehicles = vehicles;
        Drivers = drivers;
        Assignments = assignments;
        Dashboard = dashboard;
        Maintenance = maintenance;
        FuelRecords = fuelRecords;
    }

    public VehiclesViewModel Vehicles { get; }
    public DriversViewModel Drivers { get; }
    public AssignmentsViewModel Assignments { get; }
    public DashboardViewModel Dashboard { get; }
    public MaintenanceViewModel Maintenance { get; }
    public FuelRecordsViewModel FuelRecords { get; }
}
