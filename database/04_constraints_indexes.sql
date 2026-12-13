USE FleetManagementDb;
GO

IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE [name] = N'UQ_Vehicles_LicensePlate')
BEGIN
    ALTER TABLE dbo.Vehicles ADD CONSTRAINT UQ_Vehicles_LicensePlate UNIQUE (LicensePlate);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE [name] = N'UQ_Drivers_LicenseNumber')
BEGIN
    ALTER TABLE dbo.Drivers ADD CONSTRAINT UQ_Drivers_LicenseNumber UNIQUE (LicenseNumber);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_Vehicles_Year')
BEGIN
    ALTER TABLE dbo.Vehicles ADD CONSTRAINT CK_Vehicles_Year CHECK ([Year] BETWEEN 1950 AND 2100);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_Vehicles_CurrentMileage')
BEGIN
    ALTER TABLE dbo.Vehicles ADD CONSTRAINT CK_Vehicles_CurrentMileage CHECK (CurrentMileage >= 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_Vehicles_Status')
BEGIN
    ALTER TABLE dbo.Vehicles ADD CONSTRAINT CK_Vehicles_Status CHECK ([Status] IN (N'Aktív', N'Szervizben', N'Inaktív'));
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE [name] = N'FK_Assignments_Vehicles')
BEGIN
    ALTER TABLE dbo.Assignments ADD CONSTRAINT FK_Assignments_Vehicles FOREIGN KEY (VehicleId) REFERENCES dbo.Vehicles (VehicleId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE [name] = N'FK_Assignments_Drivers')
BEGIN
    ALTER TABLE dbo.Assignments ADD CONSTRAINT FK_Assignments_Drivers FOREIGN KEY (DriverId) REFERENCES dbo.Drivers (DriverId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_Assignments_DateOrder')
BEGIN
    ALTER TABLE dbo.Assignments ADD CONSTRAINT CK_Assignments_DateOrder CHECK (EndDate IS NULL OR EndDate >= StartDate);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE [name] = N'FK_Maintenance_Vehicles')
BEGIN
    ALTER TABLE dbo.Maintenance ADD CONSTRAINT FK_Maintenance_Vehicles FOREIGN KEY (VehicleId) REFERENCES dbo.Vehicles (VehicleId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_Maintenance_Cost')
BEGIN
    ALTER TABLE dbo.Maintenance ADD CONSTRAINT CK_Maintenance_Cost CHECK (Cost >= 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_Maintenance_Mileage')
BEGIN
    ALTER TABLE dbo.Maintenance ADD CONSTRAINT CK_Maintenance_Mileage CHECK (MileageAtService >= 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE [name] = N'FK_FuelRecords_Vehicles')
BEGIN
    ALTER TABLE dbo.FuelRecords ADD CONSTRAINT FK_FuelRecords_Vehicles FOREIGN KEY (VehicleId) REFERENCES dbo.Vehicles (VehicleId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_FuelRecords_Liters')
BEGIN
    ALTER TABLE dbo.FuelRecords ADD CONSTRAINT CK_FuelRecords_Liters CHECK (Liters > 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_FuelRecords_Price')
BEGIN
    ALTER TABLE dbo.FuelRecords ADD CONSTRAINT CK_FuelRecords_Price CHECK (PricePerLiter >= 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_FuelRecords_TotalCost')
BEGIN
    ALTER TABLE dbo.FuelRecords ADD CONSTRAINT CK_FuelRecords_TotalCost CHECK (TotalCost >= 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE [name] = N'CK_FuelRecords_Mileage')
BEGIN
    ALTER TABLE dbo.FuelRecords ADD CONSTRAINT CK_FuelRecords_Mileage CHECK (MileageAtFueling >= 0);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Drivers_Name' AND object_id = OBJECT_ID(N'dbo.Drivers'))
BEGIN
    CREATE INDEX IX_Drivers_Name ON dbo.Drivers (Name);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Assignments_DriverId' AND object_id = OBJECT_ID(N'dbo.Assignments'))
BEGIN
    CREATE INDEX IX_Assignments_DriverId ON dbo.Assignments (DriverId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Maintenance_VehicleId' AND object_id = OBJECT_ID(N'dbo.Maintenance'))
BEGIN
    CREATE INDEX IX_Maintenance_VehicleId ON dbo.Maintenance (VehicleId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_FuelRecords_VehicleId' AND object_id = OBJECT_ID(N'dbo.FuelRecords'))
BEGIN
    CREATE INDEX IX_FuelRecords_VehicleId ON dbo.FuelRecords (VehicleId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'UX_Assignments_ActiveVehicle' AND object_id = OBJECT_ID(N'dbo.Assignments'))
BEGIN
    CREATE UNIQUE INDEX UX_Assignments_ActiveVehicle ON dbo.Assignments (VehicleId) WHERE EndDate IS NULL;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'UX_Assignments_ActiveDriver' AND object_id = OBJECT_ID(N'dbo.Assignments'))
BEGIN
    CREATE UNIQUE INDEX UX_Assignments_ActiveDriver ON dbo.Assignments (DriverId) WHERE EndDate IS NULL;
END;
GO
