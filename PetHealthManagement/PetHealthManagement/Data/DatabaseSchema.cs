using Microsoft.Data.Sqlite;

namespace PetHealthManagement.Data;

/// <summary>
/// Versioned SQLite schema migration. The original database was created without
/// foreign keys, so version 1 rebuilds the affected tables transactionally.
/// </summary>
internal static class DatabaseSchema
{
    private const int CurrentVersion = 1;

    public static void EnsureCurrent(SqliteConnection connection)
    {
        int version = ReadUserVersion(connection);
        if (version >= CurrentVersion)
        {
            return;
        }

        using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA foreign_keys = OFF;";
            pragma.ExecuteNonQuery();
        }

        using var transaction = connection.BeginTransaction();
        try
        {
            RebuildVersionOne(connection, transaction);
            Execute(connection, transaction, "PRAGMA user_version = 1;");
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
        finally
        {
            using var pragma = connection.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
        }

        ValidateForeignKeys(connection);
    }

    private static int ReadUserVersion(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void RebuildVersionOne(SqliteConnection connection, SqliteTransaction transaction)
    {
        string[] tables =
        {
            "Owners", "Pets", "Appointments", "MedicalRecords", "Vaccinations",
            "Prescriptions", "PrescriptionItems", "MedicineCategories", "Suppliers",
            "Medicines", "ImportReceipts", "ImportItems", "Services", "Invoices",
            "InvoiceItems", "Payments", "Employees", "Doctors", "Accounts"
        };

        foreach (string table in tables)
        {
            Execute(connection, transaction, $"ALTER TABLE {table} RENAME TO {table}__legacy_v1;");
        }

        Execute(connection, transaction, @"
CREATE TABLE Owners_v1 (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL CHECK (length(trim(FullName)) > 0),
    Phone TEXT NOT NULL,
    Email TEXT,
    Address TEXT,
    CustomerGroup TEXT,
    Note TEXT
);
CREATE TABLE Pets_v1 (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    Species TEXT,
    Breed TEXT,
    Gender TEXT,
    BirthDate TEXT,
    WeightKg REAL CHECK (WeightKg IS NULL OR WeightKg >= 0),
    Microchip TEXT,
    Allergies TEXT,
    OwnerId TEXT REFERENCES Owners_v1(Id) ON DELETE RESTRICT,
    Status TEXT
);
CREATE TABLE Appointments_v1 (
    Id TEXT PRIMARY KEY,
    PetId TEXT REFERENCES Pets_v1(Id) ON DELETE RESTRICT,
    DoctorName TEXT,
    AppointmentTime TEXT,
    ServiceName TEXT,
    Status TEXT,
    Note TEXT
);
CREATE TABLE MedicalRecords_v1 (
    Id TEXT PRIMARY KEY,
    PetId TEXT REFERENCES Pets_v1(Id) ON DELETE RESTRICT,
    DoctorName TEXT,
    ExamDate TEXT,
    WeightKg REAL CHECK (WeightKg IS NULL OR WeightKg >= 0),
    TemperatureC REAL CHECK (TemperatureC IS NULL OR TemperatureC >= 0),
    HeartRate INTEGER CHECK (HeartRate IS NULL OR HeartRate >= 0),
    Symptoms TEXT,
    Diagnosis TEXT,
    TreatmentPlan TEXT,
    Services TEXT
);
CREATE TABLE Vaccinations_v1 (
    Id TEXT PRIMARY KEY,
    PetId TEXT REFERENCES Pets_v1(Id) ON DELETE RESTRICT,
    VaccineName TEXT,
    DoseNumber TEXT,
    AdministeredDate TEXT,
    NextReminderDate TEXT,
    DoctorName TEXT,
    Status TEXT
);
CREATE TABLE Prescriptions_v1 (
    Id TEXT PRIMARY KEY,
    PetId TEXT REFERENCES Pets_v1(Id) ON DELETE RESTRICT,
    RecordId TEXT REFERENCES MedicalRecords_v1(Id) ON DELETE RESTRICT,
    DoctorName TEXT,
    CreatedDate TEXT
);
CREATE TABLE PrescriptionItems_v1 (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PrescriptionId TEXT NOT NULL REFERENCES Prescriptions_v1(Id) ON DELETE CASCADE,
    MedicineName TEXT,
    Unit TEXT,
    Quantity INTEGER NOT NULL CHECK (Quantity > 0),
    Dosage TEXT,
    Days INTEGER CHECK (Days IS NULL OR Days > 0),
    UnitPrice REAL NOT NULL CHECK (UnitPrice >= 0)
);
CREATE TABLE MedicineCategories_v1 (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    Description TEXT
);
CREATE TABLE Suppliers_v1 (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    ContactPerson TEXT,
    Phone TEXT,
    Email TEXT,
    Address TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);
CREATE TABLE Medicines_v1 (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    CategoryId TEXT REFERENCES MedicineCategories_v1(Id) ON DELETE RESTRICT,
    Unit TEXT,
    ImportPrice REAL NOT NULL DEFAULT 0 CHECK (ImportPrice >= 0),
    SellPrice REAL NOT NULL DEFAULT 0 CHECK (SellPrice >= 0),
    StockQuantity INTEGER NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    MinStock INTEGER NOT NULL DEFAULT 0 CHECK (MinStock >= 0),
    Shelf TEXT,
    ExpiryDate TEXT
);
CREATE TABLE ImportReceipts_v1 (
    Id TEXT PRIMARY KEY,
    SupplierId TEXT REFERENCES Suppliers_v1(Id) ON DELETE RESTRICT,
    ImportDate TEXT
);
CREATE TABLE ImportItems_v1 (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ReceiptId TEXT NOT NULL REFERENCES ImportReceipts_v1(Id) ON DELETE CASCADE,
    MedicineId TEXT REFERENCES Medicines_v1(Id) ON DELETE RESTRICT,
    MedicineName TEXT,
    BatchNumber TEXT,
    ExpiryDate TEXT,
    Quantity INTEGER NOT NULL CHECK (Quantity > 0),
    ImportPrice REAL NOT NULL CHECK (ImportPrice >= 0)
);
CREATE TABLE Services_v1 (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    GroupName TEXT,
    DurationMinutes INTEGER NOT NULL DEFAULT 0 CHECK (DurationMinutes >= 0),
    Price REAL NOT NULL DEFAULT 0 CHECK (Price >= 0),
    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);
CREATE TABLE Invoices_v1 (
    Id TEXT PRIMARY KEY,
    PetId TEXT REFERENCES Pets_v1(Id) ON DELETE RESTRICT,
    CreatedDate TEXT,
    DiscountPercent REAL NOT NULL DEFAULT 0 CHECK (DiscountPercent BETWEEN 0 AND 100),
    Status TEXT
);
CREATE TABLE InvoiceItems_v1 (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    InvoiceId TEXT NOT NULL REFERENCES Invoices_v1(Id) ON DELETE CASCADE,
    ItemName TEXT,
    ItemType TEXT,
    Quantity INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice REAL NOT NULL CHECK (UnitPrice >= 0)
);
CREATE TABLE Payments_v1 (
    Id TEXT PRIMARY KEY,
    InvoiceId TEXT REFERENCES Invoices_v1(Id) ON DELETE RESTRICT,
    PaidDate TEXT,
    Method TEXT,
    AmountPaid REAL NOT NULL CHECK (AmountPaid > 0),
    ReferenceCode TEXT,
    Note TEXT
);
CREATE TABLE Employees_v1 (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL CHECK (length(trim(FullName)) > 0),
    Department TEXT,
    Position TEXT,
    Phone TEXT,
    HireDate TEXT,
    Status TEXT
);
CREATE TABLE Doctors_v1 (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL CHECK (length(trim(FullName)) > 0),
    Specialty TEXT,
    LicenseNumber TEXT,
    Phone TEXT,
    WorkDays TEXT,
    MonthlyCases INTEGER NOT NULL DEFAULT 0 CHECK (MonthlyCases >= 0),
    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);
CREATE TABLE Accounts_v1 (
    Username TEXT PRIMARY KEY,
    Password TEXT NOT NULL,
    EmployeeId TEXT REFERENCES Employees_v1(Id) ON DELETE RESTRICT,
    Role TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    Permissions TEXT
);
");

        string[] copyStatements =
        {
            "INSERT INTO Owners_v1 SELECT Id, FullName, Phone, Email, Address, CustomerGroup, Note FROM Owners__legacy_v1;",
            "INSERT INTO Pets_v1 SELECT Id, Name, Species, Breed, Gender, BirthDate, WeightKg, NULLIF(Microchip, ''), Allergies, NULLIF(OwnerId, ''), Status FROM Pets__legacy_v1;",
            "INSERT INTO Appointments_v1 SELECT Id, NULLIF(PetId, ''), DoctorName, AppointmentTime, ServiceName, Status, Note FROM Appointments__legacy_v1;",
            "INSERT INTO MedicalRecords_v1 SELECT Id, NULLIF(PetId, ''), DoctorName, ExamDate, WeightKg, TemperatureC, HeartRate, Symptoms, Diagnosis, TreatmentPlan, Services FROM MedicalRecords__legacy_v1;",
            "INSERT INTO Vaccinations_v1 SELECT Id, NULLIF(PetId, ''), VaccineName, DoseNumber, AdministeredDate, NextReminderDate, DoctorName, Status FROM Vaccinations__legacy_v1;",
            "INSERT INTO Prescriptions_v1 SELECT Id, NULLIF(PetId, ''), NULLIF(RecordId, ''), DoctorName, CreatedDate FROM Prescriptions__legacy_v1;",
            "INSERT INTO PrescriptionItems_v1 SELECT Id, PrescriptionId, MedicineName, Unit, Quantity, Dosage, Days, UnitPrice FROM PrescriptionItems__legacy_v1;",
            "INSERT INTO MedicineCategories_v1 SELECT Id, Name, Description FROM MedicineCategories__legacy_v1;",
            "INSERT INTO Suppliers_v1 SELECT Id, Name, ContactPerson, Phone, Email, Address, COALESCE(IsActive, 1) FROM Suppliers__legacy_v1;",
            "INSERT INTO Medicines_v1 SELECT Id, Name, NULLIF(CategoryId, ''), Unit, COALESCE(ImportPrice, 0), COALESCE(SellPrice, 0), COALESCE(StockQuantity, 0), COALESCE(MinStock, 0), Shelf, ExpiryDate FROM Medicines__legacy_v1;",
            "INSERT INTO ImportReceipts_v1 SELECT Id, NULLIF(SupplierId, ''), ImportDate FROM ImportReceipts__legacy_v1;",
            "INSERT INTO ImportItems_v1 SELECT Id, ReceiptId, NULLIF(MedicineId, ''), MedicineName, BatchNumber, ExpiryDate, Quantity, ImportPrice FROM ImportItems__legacy_v1;",
            "INSERT INTO Services_v1 SELECT Id, Name, GroupName, COALESCE(DurationMinutes, 0), COALESCE(Price, 0), COALESCE(IsActive, 1) FROM Services__legacy_v1;",
            "INSERT INTO Invoices_v1 SELECT Id, NULLIF(PetId, ''), CreatedDate, COALESCE(DiscountPercent, 0), Status FROM Invoices__legacy_v1;",
            "INSERT INTO InvoiceItems_v1 SELECT Id, InvoiceId, ItemName, ItemType, Quantity, UnitPrice FROM InvoiceItems__legacy_v1;",
            "INSERT INTO Payments_v1 SELECT Id, NULLIF(InvoiceId, ''), PaidDate, Method, AmountPaid, ReferenceCode, Note FROM Payments__legacy_v1;",
            "INSERT INTO Employees_v1 SELECT Id, FullName, Department, Position, Phone, HireDate, Status FROM Employees__legacy_v1;",
            "INSERT INTO Doctors_v1 SELECT Id, FullName, Specialty, LicenseNumber, Phone, WorkDays, COALESCE(MonthlyCases, 0), COALESCE(IsActive, 1) FROM Doctors__legacy_v1;",
            "INSERT INTO Accounts_v1 SELECT Username, Password, NULLIF(EmployeeId, ''), Role, COALESCE(IsActive, 1), Permissions FROM Accounts__legacy_v1;"
        };

        foreach (string statement in copyStatements)
        {
            Execute(connection, transaction, statement);
        }

        foreach (string table in tables)
        {
            Execute(connection, transaction, $"DROP TABLE {table}__legacy_v1;");
            Execute(connection, transaction, $"ALTER TABLE {table}_v1 RENAME TO {table};");
        }

        Execute(connection, transaction, @"
CREATE UNIQUE INDEX IF NOT EXISTS UX_Pets_Microchip
    ON Pets(Microchip) WHERE Microchip IS NOT NULL AND trim(Microchip) <> '';
CREATE UNIQUE INDEX IF NOT EXISTS UX_Doctors_LicenseNumber
    ON Doctors(LicenseNumber) WHERE LicenseNumber IS NOT NULL AND trim(LicenseNumber) <> '';
CREATE INDEX IF NOT EXISTS IX_Pets_OwnerId ON Pets(OwnerId);
CREATE INDEX IF NOT EXISTS IX_Appointments_PetId ON Appointments(PetId);
CREATE INDEX IF NOT EXISTS IX_MedicalRecords_PetId ON MedicalRecords(PetId);
CREATE INDEX IF NOT EXISTS IX_Vaccinations_PetId ON Vaccinations(PetId);
CREATE INDEX IF NOT EXISTS IX_Prescriptions_PetId ON Prescriptions(PetId);
CREATE INDEX IF NOT EXISTS IX_Medicines_CategoryId ON Medicines(CategoryId);
CREATE INDEX IF NOT EXISTS IX_ImportReceipts_SupplierId ON ImportReceipts(SupplierId);
CREATE INDEX IF NOT EXISTS IX_Invoices_PetId ON Invoices(PetId);
CREATE INDEX IF NOT EXISTS IX_Payments_InvoiceId ON Payments(InvoiceId);
CREATE INDEX IF NOT EXISTS IX_Accounts_EmployeeId ON Accounts(EmployeeId);
");
    }

    private static void ValidateForeignKeys(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_key_check;";
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            throw new InvalidOperationException(
                $"SQLite foreign-key validation failed for table '{reader.GetString(0)}'.");
        }
    }

    private static void Execute(SqliteConnection connection, SqliteTransaction transaction, string sql)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
