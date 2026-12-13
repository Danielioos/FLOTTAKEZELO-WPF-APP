USE FleetManagementDb;
GO

IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehicles
    (
        VehicleId INT IDENTITY(1,1) NOT NULL,
        LicensePlate NVARCHAR(20) NOT NULL,
        Brand NVARCHAR(50) NOT NULL,
        Model NVARCHAR(50) NOT NULL,
        [Year] INT NOT NULL,
        FuelType NVARCHAR(30) NOT NULL,
        CurrentMileage INT NOT NULL CONSTRAINT DF_Vehicles_CurrentMileage DEFAULT (0),
        [Status] NVARCHAR(30) NOT NULL CONSTRAINT DF_Vehicles_Status DEFAULT (N'Aktív'),
        CONSTRAINT PK_Vehicles PRIMARY KEY (VehicleId)
    );
END;
GO

IF OBJECT_ID(N'dbo.Drivers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Drivers
    (
        DriverId INT IDENTITY(1,1) NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(30) NULL,
        Email NVARCHAR(254) NULL,
        LicenseNumber NVARCHAR(50) NOT NULL,
        CONSTRAINT PK_Drivers PRIMARY KEY (DriverId)
    );
END;
GO

IF OBJECT_ID(N'dbo.Assignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Assignments
    (
        AssignmentId INT IDENTITY(1,1) NOT NULL,
        VehicleId INT NOT NULL,
        DriverId INT NOT NULL,
        StartDate DATE NOT NULL,
        EndDate DATE NULL,
        CONSTRAINT PK_Assignments PRIMARY KEY (AssignmentId)
    );
END;
GO

IF OBJECT_ID(N'dbo.Maintenance', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Maintenance
    (
        MaintenanceId INT IDENTITY(1,1) NOT NULL,
        VehicleId INT NOT NULL,
        ServiceDate DATE NOT NULL,
        [Description] NVARCHAR(500) NOT NULL,
        Cost DECIMAL(10,2) NOT NULL,
        MileageAtService INT NOT NULL,
        CONSTRAINT PK_Maintenance PRIMARY KEY (MaintenanceId)
    );
END;
GO

IF OBJECT_ID(N'dbo.FuelRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FuelRecords
    (
        FuelRecordId INT IDENTITY(1,1) NOT NULL,
        VehicleId INT NOT NULL,
        FuelDate DATE NOT NULL,
        Liters DECIMAL(10,2) NOT NULL,
        PricePerLiter DECIMAL(10,2) NOT NULL,
        TotalCost DECIMAL(10,2) NOT NULL,
        MileageAtFueling INT NOT NULL,
        CONSTRAINT PK_FuelRecords PRIMARY KEY (FuelRecordId)
    );
END;
GO
