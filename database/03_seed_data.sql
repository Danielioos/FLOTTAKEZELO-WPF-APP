USE FleetManagementDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE LicensePlate = N'ABC-123')
BEGIN
    INSERT INTO dbo.Vehicles (LicensePlate, Brand, Model, [Year], FuelType, CurrentMileage, [Status])
    VALUES (N'ABC-123', N'Toyota', N'Corolla', 2020, N'Benzin', 65400, N'Aktív');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE LicensePlate = N'DEF-456')
BEGIN
    INSERT INTO dbo.Vehicles (LicensePlate, Brand, Model, [Year], FuelType, CurrentMileage, [Status])
    VALUES (N'DEF-456', N'Skoda', N'Octavia', 2022, N'Dízel', 38200, N'Aktív');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Drivers WHERE LicenseNumber = N'MINTA-123456')
BEGIN
    INSERT INTO dbo.Drivers (Name, Phone, Email, LicenseNumber)
    VALUES (N'Kovács Anna', N'+36 30 123 4567', N'anna.kovacs@example.com', N'MINTA-123456');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Drivers WHERE LicenseNumber = N'MINTA-654321')
BEGIN
    INSERT INTO dbo.Drivers (Name, Phone, Email, LicenseNumber)
    VALUES (N'Nagy Péter', N'+36 20 765 4321', N'peter.nagy@example.com', N'MINTA-654321');
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Assignments AS a
    INNER JOIN dbo.Vehicles AS v ON v.VehicleId = a.VehicleId
    WHERE v.LicensePlate = N'ABC-123' AND a.EndDate IS NULL
)
BEGIN
    INSERT INTO dbo.Assignments (VehicleId, DriverId, StartDate, EndDate)
    SELECT v.VehicleId, d.DriverId, CAST(GETDATE() AS DATE), NULL
    FROM dbo.Vehicles AS v
    CROSS JOIN dbo.Drivers AS d
    WHERE v.LicensePlate = N'ABC-123'
      AND d.LicenseNumber = N'MINTA-123456';
END;

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Maintenance AS m
    INNER JOIN dbo.Vehicles AS v ON v.VehicleId = m.VehicleId
    WHERE v.LicensePlate = N'DEF-456' AND m.[Description] = N'Éves átvizsgálás'
)
BEGIN
    INSERT INTO dbo.Maintenance (VehicleId, ServiceDate, [Description], Cost, MileageAtService)
    SELECT VehicleId, DATEADD(DAY, 30, CAST(GETDATE() AS DATE)), N'Éves átvizsgálás', 30000.00, 39000
    FROM dbo.Vehicles
    WHERE LicensePlate = N'DEF-456';
END;

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.FuelRecords AS f
    INNER JOIN dbo.Vehicles AS v ON v.VehicleId = f.VehicleId
    WHERE v.LicensePlate = N'ABC-123' AND f.MileageAtFueling = 65000
)
BEGIN
    INSERT INTO dbo.FuelRecords (VehicleId, FuelDate, Liters, PricePerLiter, TotalCost, MileageAtFueling)
    SELECT VehicleId, DATEADD(DAY, -14, CAST(GETDATE() AS DATE)), 42.50, 620.00, 26350.00, 65000
    FROM dbo.Vehicles
    WHERE LicensePlate = N'ABC-123';
END;
GO
