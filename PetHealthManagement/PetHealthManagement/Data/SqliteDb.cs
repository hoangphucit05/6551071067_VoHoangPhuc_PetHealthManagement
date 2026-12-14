using System.Globalization;
using Microsoft.Data.Sqlite;
using PetHealthManagement.Models;

namespace PetHealthManagement.Data
{
    /// <summary>
    /// Quản lý kết nối, khởi tạo bảng, nạp dữ liệu và lưu trữ xuống SQLite (Data/PetHealth.db).
    /// </summary>
    public static class SqliteDb
    {
        public static string DatabasePath { get; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data", "PetHealth.db");

        private static string ConnectionString =>
            $"Data Source={DatabasePath};Foreign Keys=True;Default Timeout=5;Cache=Shared";

        /// <summary>
        /// Opens a configured connection for repository and service code.
        /// The caller owns and must dispose the returned connection.
        /// </summary>
        public static SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static void Initialize()
        {
            string? dir = Path.GetDirectoryName(DatabasePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            CreateSchema(conn);
            DatabaseSchema.EnsureCurrent(conn);

            using var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = "SELECT (SELECT COUNT(1) FROM Accounts) + (SELECT COUNT(1) FROM Owners);";
            long dataCount = (long)(checkCmd.ExecuteScalar() ?? 0L);

            if (dataCount == 0)
            {
                // Lần chạy đầu tiên: ghi dữ liệu mẫu ban đầu xuống SQLite
                SaveAll(conn);
            }
            else
            {
                LoadAll(conn);
            }
        }

        public static void SaveAll()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            PersistSnapshot(conn);
        }

        public static void LoadAll()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            LoadAll(conn);
        }

        private static void CreateSchema(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Owners (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    Phone TEXT NOT NULL,
    Email TEXT,
    Address TEXT,
    CustomerGroup TEXT,
    Note TEXT
);

CREATE TABLE IF NOT EXISTS Pets (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    Species TEXT,
    Breed TEXT,
    Gender TEXT,
    BirthDate TEXT,
    WeightKg REAL,
    Microchip TEXT,
    Allergies TEXT,
    OwnerId TEXT,
    Status TEXT
);

CREATE TABLE IF NOT EXISTS Appointments (
    Id TEXT PRIMARY KEY,
    PetId TEXT,
    DoctorName TEXT,
    AppointmentTime TEXT,
    ServiceName TEXT,
    Status TEXT,
    Note TEXT
);

CREATE TABLE IF NOT EXISTS MedicalRecords (
    Id TEXT PRIMARY KEY,
    PetId TEXT,
    DoctorName TEXT,
    ExamDate TEXT,
    WeightKg REAL,
    TemperatureC REAL,
    HeartRate INTEGER,
    Symptoms TEXT,
    Diagnosis TEXT,
    TreatmentPlan TEXT,
    Services TEXT
);

CREATE TABLE IF NOT EXISTS Vaccinations (
    Id TEXT PRIMARY KEY,
    PetId TEXT,
    VaccineName TEXT,
    DoseNumber TEXT,
    AdministeredDate TEXT,
    NextReminderDate TEXT,
    DoctorName TEXT,
    Status TEXT
);

CREATE TABLE IF NOT EXISTS Prescriptions (
    Id TEXT PRIMARY KEY,
    PetId TEXT,
    RecordId TEXT,
    DoctorName TEXT,
    CreatedDate TEXT
);

CREATE TABLE IF NOT EXISTS PrescriptionItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PrescriptionId TEXT NOT NULL,
    MedicineName TEXT,
    Unit TEXT,
    Quantity INTEGER,
    Dosage TEXT,
    Days INTEGER,
    UnitPrice REAL
);

CREATE TABLE IF NOT EXISTS MedicineCategories (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    Description TEXT
);

CREATE TABLE IF NOT EXISTS Suppliers (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    ContactPerson TEXT,
    Phone TEXT,
    Email TEXT,
    Address TEXT,
    IsActive INTEGER
);

CREATE TABLE IF NOT EXISTS Medicines (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    CategoryId TEXT,
    Unit TEXT,
    ImportPrice REAL,
    SellPrice REAL,
    StockQuantity INTEGER,
    MinStock INTEGER,
    Shelf TEXT,
    ExpiryDate TEXT
);

CREATE TABLE IF NOT EXISTS ImportReceipts (
    Id TEXT PRIMARY KEY,
    SupplierId TEXT,
    ImportDate TEXT
);

CREATE TABLE IF NOT EXISTS ImportItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ReceiptId TEXT NOT NULL,
    MedicineId TEXT,
    MedicineName TEXT,
    BatchNumber TEXT,
    ExpiryDate TEXT,
    Quantity INTEGER,
    ImportPrice REAL
);

CREATE TABLE IF NOT EXISTS Services (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    GroupName TEXT,
    DurationMinutes INTEGER,
    Price REAL,
    IsActive INTEGER
);

CREATE TABLE IF NOT EXISTS Invoices (
    Id TEXT PRIMARY KEY,
    PetId TEXT,
    CreatedDate TEXT,
    DiscountPercent REAL,
    Status TEXT
);

CREATE TABLE IF NOT EXISTS InvoiceItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    InvoiceId TEXT NOT NULL,
    ItemName TEXT,
    ItemType TEXT,
    Quantity INTEGER,
    UnitPrice REAL
);

CREATE TABLE IF NOT EXISTS Payments (
    Id TEXT PRIMARY KEY,
    InvoiceId TEXT,
    PaidDate TEXT,
    Method TEXT,
    AmountPaid REAL,
    ReferenceCode TEXT,
    Note TEXT
);

CREATE TABLE IF NOT EXISTS Employees (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    Department TEXT,
    Position TEXT,
    Phone TEXT,
    HireDate TEXT,
    Status TEXT
);

CREATE TABLE IF NOT EXISTS Doctors (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    Specialty TEXT,
    LicenseNumber TEXT,
    Phone TEXT,
    WorkDays TEXT,
    MonthlyCases INTEGER,
    IsActive INTEGER
);

CREATE TABLE IF NOT EXISTS Accounts (
    Username TEXT PRIMARY KEY,
    Password TEXT NOT NULL,
    EmployeeId TEXT,
    Role TEXT,
    IsActive INTEGER,
    Permissions TEXT
);
";
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Compatibility bridge for the current forms. It synchronizes the
        /// in-memory store in one transaction without clearing every table.
        /// New forms should use direct repository CRUD instead of this method.
        /// </summary>
        private static void PersistSnapshot(SqliteConnection conn)
        {
            // Do not interpret an unexpectedly empty store as a request to wipe the database.
            if (SampleDataStore.Owners.Count == 0 && SampleDataStore.Accounts.Count == 0)
            {
                return;
            }

            using var tx = conn.BeginTransaction();

            // Child rows are rebuilt only for their aggregate. This is atomic and
            // avoids the old database-wide DELETE sequence.
            Exec(conn, tx, "DELETE FROM PrescriptionItems;");
            Exec(conn, tx, "DELETE FROM ImportItems;");
            Exec(conn, tx, "DELETE FROM InvoiceItems;");

            DeleteMissingRows(conn, tx, "Payments", "Id", SampleDataStore.Payments.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Prescriptions", "Id", SampleDataStore.Prescriptions.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "ImportReceipts", "Id", SampleDataStore.ImportReceipts.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Invoices", "Id", SampleDataStore.Invoices.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Appointments", "Id", SampleDataStore.Appointments.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "MedicalRecords", "Id", SampleDataStore.MedicalRecords.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Vaccinations", "Id", SampleDataStore.Vaccinations.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Pets", "Id", SampleDataStore.Pets.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Owners", "Id", SampleDataStore.Owners.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Medicines", "Id", SampleDataStore.Medicines.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "MedicineCategories", "Id", SampleDataStore.MedicineCategories.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Suppliers", "Id", SampleDataStore.Suppliers.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Services", "Id", SampleDataStore.Services.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Accounts", "Username", SampleDataStore.Accounts.Select(x => x.Username));
            DeleteMissingRows(conn, tx, "Doctors", "Id", SampleDataStore.DoctorProfiles.Select(x => x.Id));
            DeleteMissingRows(conn, tx, "Employees", "Id", SampleDataStore.Employees.Select(x => x.Id));

            foreach (var owner in SampleDataStore.Owners)
            {
                Exec(conn, tx,
                    "INSERT INTO Owners (Id, FullName, Phone, Email, Address, CustomerGroup, Note) VALUES (@Id, @FullName, @Phone, @Email, @Address, @Group, @Note) " +
                    "ON CONFLICT(Id) DO UPDATE SET FullName=@FullName, Phone=@Phone, Email=@Email, Address=@Address, CustomerGroup=@Group, Note=@Note;",
                    ("@Id", owner.Id), ("@FullName", owner.FullName), ("@Phone", owner.Phone), ("@Email", owner.Email),
                    ("@Address", owner.Address), ("@Group", owner.CustomerGroup), ("@Note", owner.Note));
            }

            foreach (var pet in SampleDataStore.Pets)
            {
                Exec(conn, tx,
                    "INSERT INTO Pets (Id, Name, Species, Breed, Gender, BirthDate, WeightKg, Microchip, Allergies, OwnerId, Status) VALUES (@Id, @Name, @Species, @Breed, @Gender, @BirthDate, @Weight, @Microchip, @Allergies, @OwnerId, @Status) " +
                    "ON CONFLICT(Id) DO UPDATE SET Name=@Name, Species=@Species, Breed=@Breed, Gender=@Gender, BirthDate=@BirthDate, WeightKg=@Weight, Microchip=@Microchip, Allergies=@Allergies, OwnerId=@OwnerId, Status=@Status;",
                    ("@Id", pet.Id), ("@Name", pet.Name), ("@Species", pet.Species), ("@Breed", pet.Breed), ("@Gender", pet.Gender),
                    ("@BirthDate", pet.BirthDate.ToString("O")), ("@Weight", (double)pet.WeightKg), ("@Microchip", Optional(pet.Microchip)),
                    ("@Allergies", pet.Allergies), ("@OwnerId", Optional(pet.OwnerId)), ("@Status", pet.Status));
            }

            foreach (var appointment in SampleDataStore.Appointments)
            {
                Exec(conn, tx,
                    "INSERT INTO Appointments (Id, PetId, DoctorName, AppointmentTime, ServiceName, Status, Note) VALUES (@Id, @PetId, @Doctor, @Time, @Service, @Status, @Note) " +
                    "ON CONFLICT(Id) DO UPDATE SET PetId=@PetId, DoctorName=@Doctor, AppointmentTime=@Time, ServiceName=@Service, Status=@Status, Note=@Note;",
                    ("@Id", appointment.Id), ("@PetId", Optional(appointment.PetId)), ("@Doctor", appointment.DoctorName),
                    ("@Time", appointment.AppointmentTime.ToString("O")), ("@Service", appointment.ServiceName),
                    ("@Status", appointment.Status), ("@Note", appointment.Note));
            }

            foreach (var record in SampleDataStore.MedicalRecords)
            {
                Exec(conn, tx,
                    "INSERT INTO MedicalRecords (Id, PetId, DoctorName, ExamDate, WeightKg, TemperatureC, HeartRate, Symptoms, Diagnosis, TreatmentPlan, Services) VALUES (@Id, @PetId, @Doctor, @Date, @Weight, @Temp, @Heart, @Symptoms, @Diagnosis, @Plan, @Services) " +
                    "ON CONFLICT(Id) DO UPDATE SET PetId=@PetId, DoctorName=@Doctor, ExamDate=@Date, WeightKg=@Weight, TemperatureC=@Temp, HeartRate=@Heart, Symptoms=@Symptoms, Diagnosis=@Diagnosis, TreatmentPlan=@Plan, Services=@Services;",
                    ("@Id", record.Id), ("@PetId", Optional(record.PetId)), ("@Doctor", record.DoctorName), ("@Date", record.ExamDate.ToString("O")),
                    ("@Weight", (double)record.WeightKg), ("@Temp", (double)record.TemperatureC), ("@Heart", record.HeartRate),
                    ("@Symptoms", record.Symptoms), ("@Diagnosis", record.Diagnosis), ("@Plan", record.TreatmentPlan), ("@Services", record.Services));
            }

            foreach (var vaccination in SampleDataStore.Vaccinations)
            {
                Exec(conn, tx,
                    "INSERT INTO Vaccinations (Id, PetId, VaccineName, DoseNumber, AdministeredDate, NextReminderDate, DoctorName, Status) VALUES (@Id, @PetId, @Vaccine, @Dose, @AdminDate, @NextDate, @Doctor, @Status) " +
                    "ON CONFLICT(Id) DO UPDATE SET PetId=@PetId, VaccineName=@Vaccine, DoseNumber=@Dose, AdministeredDate=@AdminDate, NextReminderDate=@NextDate, DoctorName=@Doctor, Status=@Status;",
                    ("@Id", vaccination.Id), ("@PetId", Optional(vaccination.PetId)), ("@Vaccine", vaccination.VaccineName), ("@Dose", vaccination.DoseNumber),
                    ("@AdminDate", vaccination.AdministeredDate.ToString("O")), ("@NextDate", vaccination.NextReminderDate.ToString("O")),
                    ("@Doctor", vaccination.DoctorName), ("@Status", vaccination.Status));
            }

            foreach (var prescription in SampleDataStore.Prescriptions)
            {
                Exec(conn, tx,
                    "INSERT INTO Prescriptions (Id, PetId, RecordId, DoctorName, CreatedDate) VALUES (@Id, @PetId, @RecordId, @Doctor, @Date) " +
                    "ON CONFLICT(Id) DO UPDATE SET PetId=@PetId, RecordId=@RecordId, DoctorName=@Doctor, CreatedDate=@Date;",
                    ("@Id", prescription.Id), ("@PetId", Optional(prescription.PetId)), ("@RecordId", Optional(prescription.RecordId)),
                    ("@Doctor", prescription.DoctorName), ("@Date", prescription.CreatedDate.ToString("O")));

                foreach (var item in prescription.Items)
                {
                    Exec(conn, tx,
                        "INSERT INTO PrescriptionItems (PrescriptionId, MedicineName, Unit, Quantity, Dosage, Days, UnitPrice) VALUES (@PrescriptionId, @Medicine, @Unit, @Quantity, @Dosage, @Days, @Price);",
                        ("@PrescriptionId", prescription.Id), ("@Medicine", item.MedicineName), ("@Unit", item.Unit), ("@Quantity", item.Quantity),
                        ("@Dosage", item.Dosage), ("@Days", item.Days), ("@Price", (double)item.UnitPrice));
                }
            }

            foreach (var category in SampleDataStore.MedicineCategories)
            {
                Exec(conn, tx,
                    "INSERT INTO MedicineCategories (Id, Name, Description) VALUES (@Id, @Name, @Description) " +
                    "ON CONFLICT(Id) DO UPDATE SET Name=@Name, Description=@Description;",
                    ("@Id", category.Id), ("@Name", category.Name), ("@Description", category.Description));
            }

            foreach (var supplier in SampleDataStore.Suppliers)
            {
                Exec(conn, tx,
                    "INSERT INTO Suppliers (Id, Name, ContactPerson, Phone, Email, Address, IsActive) VALUES (@Id, @Name, @Contact, @Phone, @Email, @Address, @Active) " +
                    "ON CONFLICT(Id) DO UPDATE SET Name=@Name, ContactPerson=@Contact, Phone=@Phone, Email=@Email, Address=@Address, IsActive=@Active;",
                    ("@Id", supplier.Id), ("@Name", supplier.Name), ("@Contact", supplier.ContactPerson), ("@Phone", supplier.Phone),
                    ("@Email", supplier.Email), ("@Address", supplier.Address), ("@Active", supplier.IsActive ? 1 : 0));
            }

            foreach (var medicine in SampleDataStore.Medicines)
            {
                Exec(conn, tx,
                    "INSERT INTO Medicines (Id, Name, CategoryId, Unit, ImportPrice, SellPrice, StockQuantity, MinStock, Shelf, ExpiryDate) VALUES (@Id, @Name, @CategoryId, @Unit, @ImportPrice, @SellPrice, @Stock, @MinStock, @Shelf, @Expiry) " +
                    "ON CONFLICT(Id) DO UPDATE SET Name=@Name, CategoryId=@CategoryId, Unit=@Unit, ImportPrice=@ImportPrice, SellPrice=@SellPrice, StockQuantity=@Stock, MinStock=@MinStock, Shelf=@Shelf, ExpiryDate=@Expiry;",
                    ("@Id", medicine.Id), ("@Name", medicine.Name), ("@CategoryId", Optional(medicine.CategoryId)), ("@Unit", medicine.Unit),
                    ("@ImportPrice", (double)medicine.ImportPrice), ("@SellPrice", (double)medicine.SellPrice), ("@Stock", medicine.StockQuantity),
                    ("@MinStock", medicine.MinStock), ("@Shelf", medicine.Shelf), ("@Expiry", medicine.ExpiryDate.ToString("O")));
            }

            foreach (var receipt in SampleDataStore.ImportReceipts)
            {
                Exec(conn, tx,
                    "INSERT INTO ImportReceipts (Id, SupplierId, ImportDate) VALUES (@Id, @SupplierId, @Date) " +
                    "ON CONFLICT(Id) DO UPDATE SET SupplierId=@SupplierId, ImportDate=@Date;",
                    ("@Id", receipt.Id), ("@SupplierId", Optional(receipt.SupplierId)), ("@Date", receipt.ImportDate.ToString("O")));

                foreach (var item in receipt.Items)
                {
                    Exec(conn, tx,
                        "INSERT INTO ImportItems (ReceiptId, MedicineId, MedicineName, BatchNumber, ExpiryDate, Quantity, ImportPrice) VALUES (@ReceiptId, @MedicineId, @MedicineName, @Batch, @Expiry, @Quantity, @Price);",
                        ("@ReceiptId", receipt.Id), ("@MedicineId", Optional(item.MedicineId)), ("@MedicineName", item.MedicineName),
                        ("@Batch", item.BatchNumber), ("@Expiry", item.ExpiryDate.ToString("O")), ("@Quantity", item.Quantity), ("@Price", (double)item.ImportPrice));
                }
            }

            foreach (var service in SampleDataStore.Services)
            {
                Exec(conn, tx,
                    "INSERT INTO Services (Id, Name, GroupName, DurationMinutes, Price, IsActive) VALUES (@Id, @Name, @Group, @Duration, @Price, @Active) " +
                    "ON CONFLICT(Id) DO UPDATE SET Name=@Name, GroupName=@Group, DurationMinutes=@Duration, Price=@Price, IsActive=@Active;",
                    ("@Id", service.Id), ("@Name", service.Name), ("@Group", service.Group), ("@Duration", service.DurationMinutes),
                    ("@Price", (double)service.Price), ("@Active", service.IsActive ? 1 : 0));
            }

            foreach (var invoice in SampleDataStore.Invoices)
            {
                Exec(conn, tx,
                    "INSERT INTO Invoices (Id, PetId, CreatedDate, DiscountPercent, Status) VALUES (@Id, @PetId, @Date, @Discount, @Status) " +
                    "ON CONFLICT(Id) DO UPDATE SET PetId=@PetId, CreatedDate=@Date, DiscountPercent=@Discount, Status=@Status;",
                    ("@Id", invoice.Id), ("@PetId", Optional(invoice.PetId)), ("@Date", invoice.CreatedDate.ToString("O")),
                    ("@Discount", (double)invoice.DiscountPercent), ("@Status", invoice.Status));

                foreach (var item in invoice.Items)
                {
                    Exec(conn, tx,
                        "INSERT INTO InvoiceItems (InvoiceId, ItemName, ItemType, Quantity, UnitPrice) VALUES (@InvoiceId, @ItemName, @ItemType, @Quantity, @Price);",
                        ("@InvoiceId", invoice.Id), ("@ItemName", item.ItemName), ("@ItemType", item.ItemType),
                        ("@Quantity", item.Quantity), ("@Price", (double)item.UnitPrice));
                }
            }

            foreach (var payment in SampleDataStore.Payments)
            {
                Exec(conn, tx,
                    "INSERT INTO Payments (Id, InvoiceId, PaidDate, Method, AmountPaid, ReferenceCode, Note) VALUES (@Id, @InvoiceId, @Date, @Method, @Amount, @Reference, @Note) " +
                    "ON CONFLICT(Id) DO UPDATE SET InvoiceId=@InvoiceId, PaidDate=@Date, Method=@Method, AmountPaid=@Amount, ReferenceCode=@Reference, Note=@Note;",
                    ("@Id", payment.Id), ("@InvoiceId", Optional(payment.InvoiceId)), ("@Date", payment.PaidDate.ToString("O")),
                    ("@Method", payment.Method), ("@Amount", (double)payment.AmountPaid), ("@Reference", payment.ReferenceCode), ("@Note", payment.Note));
            }

            foreach (var employee in SampleDataStore.Employees)
            {
                Exec(conn, tx,
                    "INSERT INTO Employees (Id, FullName, Department, Position, Phone, HireDate, Status) VALUES (@Id, @Name, @Department, @Position, @Phone, @HireDate, @Status) " +
                    "ON CONFLICT(Id) DO UPDATE SET FullName=@Name, Department=@Department, Position=@Position, Phone=@Phone, HireDate=@HireDate, Status=@Status;",
                    ("@Id", employee.Id), ("@Name", employee.FullName), ("@Department", employee.Department), ("@Position", employee.Position),
                    ("@Phone", employee.Phone), ("@HireDate", employee.HireDate.ToString("O")), ("@Status", employee.Status));
            }

            foreach (var doctor in SampleDataStore.DoctorProfiles)
            {
                Exec(conn, tx,
                    "INSERT INTO Doctors (Id, FullName, Specialty, LicenseNumber, Phone, WorkDays, MonthlyCases, IsActive) VALUES (@Id, @Name, @Specialty, @License, @Phone, @WorkDays, @Cases, @Active) " +
                    "ON CONFLICT(Id) DO UPDATE SET FullName=@Name, Specialty=@Specialty, LicenseNumber=@License, Phone=@Phone, WorkDays=@WorkDays, MonthlyCases=@Cases, IsActive=@Active;",
                    ("@Id", doctor.Id), ("@Name", doctor.FullName), ("@Specialty", doctor.Specialty), ("@License", doctor.LicenseNumber),
                    ("@Phone", doctor.Phone), ("@WorkDays", doctor.WorkDays), ("@Cases", doctor.MonthlyCases), ("@Active", doctor.IsActive ? 1 : 0));
            }

            foreach (var account in SampleDataStore.Accounts)
            {
                Exec(conn, tx,
                    "INSERT INTO Accounts (Username, Password, EmployeeId, Role, IsActive, Permissions) VALUES (@Username, @Password, @EmployeeId, @Role, @Active, @Permissions) " +
                    "ON CONFLICT(Username) DO UPDATE SET Password=@Password, EmployeeId=@EmployeeId, Role=@Role, IsActive=@Active, Permissions=@Permissions;",
                    ("@Username", account.Username), ("@Password", account.Password), ("@EmployeeId", Optional(account.EmployeeId)),
                    ("@Role", account.Role), ("@Active", account.IsActive ? 1 : 0), ("@Permissions", string.Join("|", account.Permissions)));
            }

            tx.Commit();
        }

        private static void DeleteMissingRows(SqliteConnection conn, SqliteTransaction tx, string table, string keyColumn, IEnumerable<string> ids)
        {
            var values = ids.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal).ToList();
            using var command = conn.CreateCommand();
            command.Transaction = tx;

            if (values.Count == 0)
            {
                command.CommandText = $"DELETE FROM {table};";
            }
            else
            {
                var parameters = values.Select((_, index) => $"@id{index}").ToArray();
                command.CommandText = $"DELETE FROM {table} WHERE {keyColumn} NOT IN ({string.Join(",", parameters)});";
                for (int i = 0; i < values.Count; i++)
                {
                    command.Parameters.AddWithValue(parameters[i], values[i]);
                }
            }

            command.ExecuteNonQuery();
        }

        private static object Optional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;

        private static void SaveAll(SqliteConnection conn)
        {
            using var tx = conn.BeginTransaction();

            string[] clearTables =
            {
                "PrescriptionItems", "Prescriptions",
                "ImportItems", "ImportReceipts",
                "InvoiceItems", "Payments", "Invoices",
                "Appointments", "MedicalRecords", "Vaccinations",
                "Pets", "Owners",
                "Medicines", "MedicineCategories", "Suppliers",
                "Services", "Accounts", "Doctors", "Employees"
            };

            foreach (var table in clearTables)
            {
                using var del = conn.CreateCommand();
                del.Transaction = tx;
                del.CommandText = $"DELETE FROM {table};";
                del.ExecuteNonQuery();
            }

            foreach (var o in SampleDataStore.Owners)
            {
                Exec(conn, tx,
                    "INSERT INTO Owners (Id, FullName, Phone, Email, Address, CustomerGroup, Note) VALUES (@Id, @FullName, @Phone, @Email, @Address, @Group, @Note);",
                    ("@Id", o.Id), ("@FullName", o.FullName), ("@Phone", o.Phone), ("@Email", o.Email),
                    ("@Address", o.Address), ("@Group", o.CustomerGroup), ("@Note", o.Note));
            }

            foreach (var p in SampleDataStore.Pets)
            {
                Exec(conn, tx,
                    "INSERT INTO Pets (Id, Name, Species, Breed, Gender, BirthDate, WeightKg, Microchip, Allergies, OwnerId, Status) VALUES (@Id, @Name, @Species, @Breed, @Gender, @BirthDate, @WeightKg, @Microchip, @Allergies, @OwnerId, @Status);",
                    ("@Id", p.Id), ("@Name", p.Name), ("@Species", p.Species), ("@Breed", p.Breed), ("@Gender", p.Gender),
                    ("@BirthDate", p.BirthDate.ToString("O")), ("@WeightKg", (double)p.WeightKg),
                    ("@Microchip", p.Microchip), ("@Allergies", p.Allergies), ("@OwnerId", p.OwnerId), ("@Status", p.Status));
            }

            foreach (var a in SampleDataStore.Appointments)
            {
                Exec(conn, tx,
                    "INSERT INTO Appointments (Id, PetId, DoctorName, AppointmentTime, ServiceName, Status, Note) VALUES (@Id, @PetId, @Doctor, @Time, @Service, @Status, @Note);",
                    ("@Id", a.Id), ("@PetId", a.PetId), ("@Doctor", a.DoctorName),
                    ("@Time", a.AppointmentTime.ToString("O")), ("@Service", a.ServiceName),
                    ("@Status", a.Status), ("@Note", a.Note));
            }

            foreach (var r in SampleDataStore.MedicalRecords)
            {
                Exec(conn, tx,
                    "INSERT INTO MedicalRecords (Id, PetId, DoctorName, ExamDate, WeightKg, TemperatureC, HeartRate, Symptoms, Diagnosis, TreatmentPlan, Services) VALUES (@Id, @PetId, @Doctor, @Date, @Weight, @Temp, @Heart, @Sym, @Diag, @Plan, @Services);",
                    ("@Id", r.Id), ("@PetId", r.PetId), ("@Doctor", r.DoctorName), ("@Date", r.ExamDate.ToString("O")),
                    ("@Weight", (double)r.WeightKg), ("@Temp", (double)r.TemperatureC), ("@Heart", r.HeartRate),
                    ("@Sym", r.Symptoms), ("@Diag", r.Diagnosis), ("@Plan", r.TreatmentPlan), ("@Services", r.Services));
            }

            foreach (var v in SampleDataStore.Vaccinations)
            {
                Exec(conn, tx,
                    "INSERT INTO Vaccinations (Id, PetId, VaccineName, DoseNumber, AdministeredDate, NextReminderDate, DoctorName, Status) VALUES (@Id, @PetId, @Vac, @Dose, @AdminDate, @NextDate, @Doctor, @Status);",
                    ("@Id", v.Id), ("@PetId", v.PetId), ("@Vac", v.VaccineName), ("@Dose", v.DoseNumber),
                    ("@AdminDate", v.AdministeredDate.ToString("O")), ("@NextDate", v.NextReminderDate.ToString("O")),
                    ("@Doctor", v.DoctorName), ("@Status", v.Status));
            }

            foreach (var pr in SampleDataStore.Prescriptions)
            {
                Exec(conn, tx,
                    "INSERT INTO Prescriptions (Id, PetId, RecordId, DoctorName, CreatedDate) VALUES (@Id, @PetId, @RecordId, @Doctor, @Date);",
                    ("@Id", pr.Id), ("@PetId", pr.PetId), ("@RecordId", pr.RecordId),
                    ("@Doctor", pr.DoctorName), ("@Date", pr.CreatedDate.ToString("O")));

                foreach (var item in pr.Items)
                {
                    Exec(conn, tx,
                        "INSERT INTO PrescriptionItems (PrescriptionId, MedicineName, Unit, Quantity, Dosage, Days, UnitPrice) VALUES (@Pid, @Med, @Unit, @Qty, @Dosage, @Days, @Price);",
                        ("@Pid", pr.Id), ("@Med", item.MedicineName), ("@Unit", item.Unit), ("@Qty", item.Quantity),
                        ("@Dosage", item.Dosage), ("@Days", item.Days), ("@Price", (double)item.UnitPrice));
                }
            }

            foreach (var c in SampleDataStore.MedicineCategories)
            {
                Exec(conn, tx,
                    "INSERT INTO MedicineCategories (Id, Name, Description) VALUES (@Id, @Name, @Desc);",
                    ("@Id", c.Id), ("@Name", c.Name), ("@Desc", c.Description));
            }

            foreach (var s in SampleDataStore.Suppliers)
            {
                Exec(conn, tx,
                    "INSERT INTO Suppliers (Id, Name, ContactPerson, Phone, Email, Address, IsActive) VALUES (@Id, @Name, @Contact, @Phone, @Email, @Address, @Active);",
                    ("@Id", s.Id), ("@Name", s.Name), ("@Contact", s.ContactPerson), ("@Phone", s.Phone),
                    ("@Email", s.Email), ("@Address", s.Address), ("@Active", s.IsActive ? 1 : 0));
            }

            foreach (var m in SampleDataStore.Medicines)
            {
                Exec(conn, tx,
                    "INSERT INTO Medicines (Id, Name, CategoryId, Unit, ImportPrice, SellPrice, StockQuantity, MinStock, Shelf, ExpiryDate) VALUES (@Id, @Name, @CatId, @Unit, @Imp, @Sell, @Stock, @Min, @Shelf, @Exp);",
                    ("@Id", m.Id), ("@Name", m.Name), ("@CatId", m.CategoryId), ("@Unit", m.Unit),
                    ("@Imp", (double)m.ImportPrice), ("@Sell", (double)m.SellPrice), ("@Stock", m.StockQuantity),
                    ("@Min", m.MinStock), ("@Shelf", m.Shelf), ("@Exp", m.ExpiryDate.ToString("O")));
            }

            foreach (var ir in SampleDataStore.ImportReceipts)
            {
                Exec(conn, tx,
                    "INSERT INTO ImportReceipts (Id, SupplierId, ImportDate) VALUES (@Id, @SupId, @Date);",
                    ("@Id", ir.Id), ("@SupId", ir.SupplierId), ("@Date", ir.ImportDate.ToString("O")));

                foreach (var item in ir.Items)
                {
                    Exec(conn, tx,
                        "INSERT INTO ImportItems (ReceiptId, MedicineId, MedicineName, BatchNumber, ExpiryDate, Quantity, ImportPrice) VALUES (@Rid, @Mid, @Mname, @Batch, @Exp, @Qty, @Price);",
                        ("@Rid", ir.Id), ("@Mid", item.MedicineId), ("@Mname", item.MedicineName),
                        ("@Batch", item.BatchNumber), ("@Exp", item.ExpiryDate.ToString("O")),
                        ("@Qty", item.Quantity), ("@Price", (double)item.ImportPrice));
                }
            }

            foreach (var sv in SampleDataStore.Services)
            {
                Exec(conn, tx,
                    "INSERT INTO Services (Id, Name, GroupName, DurationMinutes, Price, IsActive) VALUES (@Id, @Name, @Grp, @Dur, @Price, @Active);",
                    ("@Id", sv.Id), ("@Name", sv.Name), ("@Grp", sv.Group), ("@Dur", sv.DurationMinutes),
                    ("@Price", (double)sv.Price), ("@Active", sv.IsActive ? 1 : 0));
            }

            foreach (var inv in SampleDataStore.Invoices)
            {
                Exec(conn, tx,
                    "INSERT INTO Invoices (Id, PetId, CreatedDate, DiscountPercent, Status) VALUES (@Id, @PetId, @Date, @Disc, @Status);",
                    ("@Id", inv.Id), ("@PetId", inv.PetId), ("@Date", inv.CreatedDate.ToString("O")),
                    ("@Disc", (double)inv.DiscountPercent), ("@Status", inv.Status));

                foreach (var item in inv.Items)
                {
                    Exec(conn, tx,
                        "INSERT INTO InvoiceItems (InvoiceId, ItemName, ItemType, Quantity, UnitPrice) VALUES (@Iid, @Name, @Type, @Qty, @Price);",
                        ("@Iid", inv.Id), ("@Name", item.ItemName), ("@Type", item.ItemType),
                        ("@Qty", item.Quantity), ("@Price", (double)item.UnitPrice));
                }
            }

            foreach (var pay in SampleDataStore.Payments)
            {
                Exec(conn, tx,
                    "INSERT INTO Payments (Id, InvoiceId, PaidDate, Method, AmountPaid, ReferenceCode, Note) VALUES (@Id, @Iid, @Date, @Method, @Amount, @Ref, @Note);",
                    ("@Id", pay.Id), ("@Iid", pay.InvoiceId), ("@Date", pay.PaidDate.ToString("O")),
                    ("@Method", pay.Method), ("@Amount", (double)pay.AmountPaid),
                    ("@Ref", pay.ReferenceCode), ("@Note", pay.Note));
            }

            foreach (var emp in SampleDataStore.Employees)
            {
                Exec(conn, tx,
                    "INSERT INTO Employees (Id, FullName, Department, Position, Phone, HireDate, Status) VALUES (@Id, @Name, @Dept, @Pos, @Phone, @Hire, @Status);",
                    ("@Id", emp.Id), ("@Name", emp.FullName), ("@Dept", emp.Department), ("@Pos", emp.Position),
                    ("@Phone", emp.Phone), ("@Hire", emp.HireDate.ToString("O")), ("@Status", emp.Status));
            }

            foreach (var doc in SampleDataStore.DoctorProfiles)
            {
                Exec(conn, tx,
                    "INSERT INTO Doctors (Id, FullName, Specialty, LicenseNumber, Phone, WorkDays, MonthlyCases, IsActive) VALUES (@Id, @Name, @Spec, @Lic, @Phone, @Days, @Cases, @Active);",
                    ("@Id", doc.Id), ("@Name", doc.FullName), ("@Spec", doc.Specialty), ("@Lic", doc.LicenseNumber),
                    ("@Phone", doc.Phone), ("@Days", doc.WorkDays), ("@Cases", doc.MonthlyCases), ("@Active", doc.IsActive ? 1 : 0));
            }

            foreach (var acc in SampleDataStore.Accounts)
            {
                Exec(conn, tx,
                    "INSERT INTO Accounts (Username, Password, EmployeeId, Role, IsActive, Permissions) VALUES (@User, @Pass, @EmpId, @Role, @Active, @Perms);",
                    ("@User", acc.Username), ("@Pass", acc.Password), ("@EmpId", acc.EmployeeId),
                    ("@Role", acc.Role), ("@Active", acc.IsActive ? 1 : 0),
                    ("@Perms", string.Join("|", acc.Permissions)));
            }

            tx.Commit();
        }

        private static void LoadAll(SqliteConnection conn)
        {
            SampleDataStore.Owners.Clear();
            ReadRows(conn, "SELECT Id, FullName, Phone, Email, Address, CustomerGroup, Note FROM Owners;", r =>
                SampleDataStore.Owners.Add(new OwnerModel
                {
                    Id = r.GetString(0),
                    FullName = r.GetString(1),
                    Phone = r.GetString(2),
                    Email = Str(r, 3),
                    Address = Str(r, 4),
                    CustomerGroup = Str(r, 5, "Thường"),
                    Note = Str(r, 6)
                }));

            SampleDataStore.Pets.Clear();
            ReadRows(conn, "SELECT Id, Name, Species, Breed, Gender, BirthDate, WeightKg, Microchip, Allergies, OwnerId, Status FROM Pets;", r =>
                SampleDataStore.Pets.Add(new PetModel
                {
                    Id = r.GetString(0),
                    Name = r.GetString(1),
                    Species = Str(r, 2, "Chó"),
                    Breed = Str(r, 3),
                    Gender = Str(r, 4, "Đực"),
                    BirthDate = ParseDate(Str(r, 5)),
                    WeightKg = (decimal)r.GetDouble(6),
                    Microchip = Str(r, 7),
                    Allergies = Str(r, 8),
                    OwnerId = Str(r, 9),
                    Status = Str(r, 10, "Đang theo dõi")
                }));

            SampleDataStore.Appointments.Clear();
            ReadRows(conn, "SELECT Id, PetId, DoctorName, AppointmentTime, ServiceName, Status, Note FROM Appointments;", r =>
                SampleDataStore.Appointments.Add(new AppointmentModel
                {
                    Id = r.GetString(0),
                    PetId = Str(r, 1),
                    DoctorName = Str(r, 2),
                    AppointmentTime = ParseDate(Str(r, 3)),
                    ServiceName = Str(r, 4),
                    Status = Str(r, 5, "Chờ khám"),
                    Note = Str(r, 6)
                }));

            SampleDataStore.MedicalRecords.Clear();
            ReadRows(conn, "SELECT Id, PetId, DoctorName, ExamDate, WeightKg, TemperatureC, HeartRate, Symptoms, Diagnosis, TreatmentPlan, Services FROM MedicalRecords;", r =>
                SampleDataStore.MedicalRecords.Add(new MedicalRecordModel
                {
                    Id = r.GetString(0),
                    PetId = Str(r, 1),
                    DoctorName = Str(r, 2),
                    ExamDate = ParseDate(Str(r, 3)),
                    WeightKg = (decimal)r.GetDouble(4),
                    TemperatureC = (decimal)r.GetDouble(5),
                    HeartRate = r.GetInt32(6),
                    Symptoms = Str(r, 7),
                    Diagnosis = Str(r, 8),
                    TreatmentPlan = Str(r, 9),
                    Services = Str(r, 10)
                }));

            SampleDataStore.Vaccinations.Clear();
            ReadRows(conn, "SELECT Id, PetId, VaccineName, DoseNumber, AdministeredDate, NextReminderDate, DoctorName, Status FROM Vaccinations;", r =>
                SampleDataStore.Vaccinations.Add(new VaccinationModel
                {
                    Id = r.GetString(0),
                    PetId = Str(r, 1),
                    VaccineName = Str(r, 2),
                    DoseNumber = Str(r, 3),
                    AdministeredDate = ParseDate(Str(r, 4)),
                    NextReminderDate = ParseDate(Str(r, 5)),
                    DoctorName = Str(r, 6),
                    Status = Str(r, 7)
                }));

            SampleDataStore.Prescriptions.Clear();
            ReadRows(conn, "SELECT Id, PetId, RecordId, DoctorName, CreatedDate FROM Prescriptions;", r =>
                SampleDataStore.Prescriptions.Add(new PrescriptionModel
                {
                    Id = r.GetString(0),
                    PetId = Str(r, 1),
                    RecordId = Str(r, 2),
                    DoctorName = Str(r, 3),
                    CreatedDate = ParseDate(Str(r, 4))
                }));

            ReadRows(conn, "SELECT PrescriptionId, MedicineName, Unit, Quantity, Dosage, Days, UnitPrice FROM PrescriptionItems;", r =>
            {
                var p = SampleDataStore.Prescriptions.FirstOrDefault(x => x.Id == r.GetString(0));
                p?.Items.Add(new PrescriptionItemModel
                {
                    MedicineName = Str(r, 1),
                    Unit = Str(r, 2),
                    Quantity = r.GetInt32(3),
                    Dosage = Str(r, 4),
                    Days = r.GetInt32(5),
                    UnitPrice = (decimal)r.GetDouble(6)
                });
            });

            SampleDataStore.MedicineCategories.Clear();
            ReadRows(conn, "SELECT Id, Name, Description FROM MedicineCategories;", r =>
                SampleDataStore.MedicineCategories.Add(new MedicineCategoryModel
                {
                    Id = r.GetString(0),
                    Name = r.GetString(1),
                    Description = Str(r, 2)
                }));

            SampleDataStore.Suppliers.Clear();
            ReadRows(conn, "SELECT Id, Name, ContactPerson, Phone, Email, Address, IsActive FROM Suppliers;", r =>
                SampleDataStore.Suppliers.Add(new SupplierModel
                {
                    Id = r.GetString(0),
                    Name = r.GetString(1),
                    ContactPerson = Str(r, 2),
                    Phone = Str(r, 3),
                    Email = Str(r, 4),
                    Address = Str(r, 5),
                    IsActive = r.GetInt32(6) == 1
                }));

            SampleDataStore.Medicines.Clear();
            ReadRows(conn, "SELECT Id, Name, CategoryId, Unit, ImportPrice, SellPrice, StockQuantity, MinStock, Shelf, ExpiryDate FROM Medicines;", r =>
                SampleDataStore.Medicines.Add(new MedicineModel
                {
                    Id = r.GetString(0),
                    Name = r.GetString(1),
                    CategoryId = Str(r, 2),
                    Unit = Str(r, 3),
                    ImportPrice = (decimal)r.GetDouble(4),
                    SellPrice = (decimal)r.GetDouble(5),
                    StockQuantity = r.GetInt32(6),
                    MinStock = r.GetInt32(7),
                    Shelf = Str(r, 8),
                    ExpiryDate = ParseDate(Str(r, 9))
                }));

            SampleDataStore.ImportReceipts.Clear();
            ReadRows(conn, "SELECT Id, SupplierId, ImportDate FROM ImportReceipts;", r =>
                SampleDataStore.ImportReceipts.Add(new ImportReceiptModel
                {
                    Id = r.GetString(0),
                    SupplierId = Str(r, 1),
                    ImportDate = ParseDate(Str(r, 2))
                }));

            ReadRows(conn, "SELECT ReceiptId, MedicineId, MedicineName, BatchNumber, ExpiryDate, Quantity, ImportPrice FROM ImportItems;", r =>
            {
                var ir = SampleDataStore.ImportReceipts.FirstOrDefault(x => x.Id == r.GetString(0));
                ir?.Items.Add(new ImportItemModel
                {
                    MedicineId = Str(r, 1),
                    MedicineName = Str(r, 2),
                    BatchNumber = Str(r, 3),
                    ExpiryDate = ParseDate(Str(r, 4)),
                    Quantity = r.GetInt32(5),
                    ImportPrice = (decimal)r.GetDouble(6)
                });
            });

            SampleDataStore.Services.Clear();
            ReadRows(conn, "SELECT Id, Name, GroupName, DurationMinutes, Price, IsActive FROM Services;", r =>
                SampleDataStore.Services.Add(new ServiceModel
                {
                    Id = r.GetString(0),
                    Name = r.GetString(1),
                    Group = Str(r, 2),
                    DurationMinutes = r.GetInt32(3),
                    Price = (decimal)r.GetDouble(4),
                    IsActive = r.GetInt32(5) == 1
                }));

            SampleDataStore.Invoices.Clear();
            ReadRows(conn, "SELECT Id, PetId, CreatedDate, DiscountPercent, Status FROM Invoices;", r =>
                SampleDataStore.Invoices.Add(new InvoiceModel
                {
                    Id = r.GetString(0),
                    PetId = Str(r, 1),
                    CreatedDate = ParseDate(Str(r, 2)),
                    DiscountPercent = (decimal)r.GetDouble(3),
                    Status = Str(r, 4, "Chưa thanh toán")
                }));

            ReadRows(conn, "SELECT InvoiceId, ItemName, ItemType, Quantity, UnitPrice FROM InvoiceItems;", r =>
            {
                var inv = SampleDataStore.Invoices.FirstOrDefault(x => x.Id == r.GetString(0));
                inv?.Items.Add(new InvoiceItemModel
                {
                    ItemName = Str(r, 1),
                    ItemType = Str(r, 2),
                    Quantity = r.GetInt32(3),
                    UnitPrice = (decimal)r.GetDouble(4)
                });
            });

            SampleDataStore.Payments.Clear();
            ReadRows(conn, "SELECT Id, InvoiceId, PaidDate, Method, AmountPaid, ReferenceCode, Note FROM Payments;", r =>
                SampleDataStore.Payments.Add(new PaymentModel
                {
                    Id = r.GetString(0),
                    InvoiceId = Str(r, 1),
                    PaidDate = ParseDate(Str(r, 2)),
                    Method = Str(r, 3),
                    AmountPaid = (decimal)r.GetDouble(4),
                    ReferenceCode = Str(r, 5),
                    Note = Str(r, 6)
                }));

            SampleDataStore.Employees.Clear();
            ReadRows(conn, "SELECT Id, FullName, Department, Position, Phone, HireDate, Status FROM Employees;", r =>
                SampleDataStore.Employees.Add(new EmployeeModel
                {
                    Id = r.GetString(0),
                    FullName = r.GetString(1),
                    Department = Str(r, 2),
                    Position = Str(r, 3),
                    Phone = Str(r, 4),
                    HireDate = ParseDate(Str(r, 5)),
                    Status = Str(r, 6)
                }));

            SampleDataStore.DoctorProfiles.Clear();
            SampleDataStore.Doctors.Clear();
            ReadRows(conn, "SELECT Id, FullName, Specialty, LicenseNumber, Phone, WorkDays, MonthlyCases, IsActive FROM Doctors;", r =>
            {
                var doc = new DoctorModel
                {
                    Id = r.GetString(0),
                    FullName = r.GetString(1),
                    Specialty = Str(r, 2),
                    LicenseNumber = Str(r, 3),
                    Phone = Str(r, 4),
                    WorkDays = Str(r, 5),
                    MonthlyCases = r.GetInt32(6),
                    IsActive = r.GetInt32(7) == 1
                };
                SampleDataStore.DoctorProfiles.Add(doc);
                if (doc.IsActive) SampleDataStore.Doctors.Add(doc.FullName);
            });

            SampleDataStore.Accounts.Clear();
            ReadRows(conn, "SELECT Username, Password, EmployeeId, Role, IsActive, Permissions FROM Accounts;", r =>
                SampleDataStore.Accounts.Add(new AccountModel
                {
                    Username = r.GetString(0),
                    Password = r.GetString(1),
                    EmployeeId = Str(r, 2),
                    Role = Str(r, 3),
                    IsActive = r.GetInt32(4) == 1,
                    Permissions = Str(r, 5).Split('|', StringSplitOptions.RemoveEmptyEntries).ToList()
                }));
        }

        private static void Exec(SqliteConnection conn, SqliteTransaction tx, string sql, params (string Name, object? Value)[] parameters)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = sql;
            foreach (var (name, value) in parameters)
            {
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }
            cmd.ExecuteNonQuery();
        }

        private static void ReadRows(SqliteConnection conn, string sql, Action<SqliteDataReader> map)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                map(reader);
            }
        }

        private static string Str(SqliteDataReader r, int idx, string fallback = "") =>
            r.IsDBNull(idx) ? fallback : r.GetString(idx);

        private static DateTime ParseDate(string raw) =>
            DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt)
                ? dt
                : DateTime.Today;
    }
}
