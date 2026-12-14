namespace PetHealthManagement.Models
{
    public sealed class OwnerModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string CustomerGroup { get; set; } = "Thường";
        public string Note { get; set; } = string.Empty;
    }

    public sealed class PetModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = "Chó";
        public string Breed { get; set; } = string.Empty;
        public string Gender { get; set; } = "Đực";
        public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-2);
        public decimal WeightKg { get; set; } = 5.0m;
        public string Microchip { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public string Status { get; set; } = "Đang theo dõi";
    }

    public sealed class AppointmentModel
    {
        public string Id { get; set; } = string.Empty;
        public string PetId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentTime { get; set; } = DateTime.Today.AddHours(9);
        public string ServiceName { get; set; } = string.Empty;
        public string Status { get; set; } = "Chờ khám"; // Chờ khám, Đang khám, Hoàn thành, Đã hủy
        public string Note { get; set; } = string.Empty;
    }

    public sealed class MedicalRecordModel
    {
        public string Id { get; set; } = string.Empty;
        public string PetId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; } = DateTime.Now;
        public decimal WeightKg { get; set; }
        public decimal TemperatureC { get; set; } = 38.5m;
        public int HeartRate { get; set; } = 90;
        public string Symptoms { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string TreatmentPlan { get; set; } = string.Empty;
        public string Services { get; set; } = string.Empty;
    }

    public sealed class VaccinationModel
    {
        public string Id { get; set; } = string.Empty;
        public string PetId { get; set; } = string.Empty;
        public string VaccineName { get; set; } = string.Empty;
        public string DoseNumber { get; set; } = "Mũi 1";
        public DateTime AdministeredDate { get; set; } = DateTime.Today;
        public DateTime NextReminderDate { get; set; } = DateTime.Today.AddYears(1);
        public string DoctorName { get; set; } = string.Empty;
        public string Status { get; set; } = "Đã tiêm";
    }

    public sealed class PrescriptionItemModel
    {
        public string MedicineName { get; set; } = string.Empty;
        public string Unit { get; set; } = "Viên";
        public int Quantity { get; set; } = 1;
        public string Dosage { get; set; } = string.Empty;
        public int Days { get; set; } = 5;
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }

    public sealed class PrescriptionModel
    {
        public string Id { get; set; } = string.Empty;
        public string PetId { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public List<PrescriptionItemModel> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(i => i.LineTotal);
    }

    public sealed class MedicineCategoryModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public sealed class SupplierModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public sealed class MedicineModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        public string Unit { get; set; } = "Viên";
        public decimal ImportPrice { get; set; }
        public decimal SellPrice { get; set; }
        public int StockQuantity { get; set; }
        public int MinStock { get; set; } = 10;
        public string Shelf { get; set; } = "Kệ A1";
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddMonths(12);
    }

    public sealed class ImportItemModel
    {
        public string MedicineId { get; set; } = string.Empty;
        public string MedicineName { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);
        public int Quantity { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal LineTotal => Quantity * ImportPrice;
    }

    public sealed class ImportReceiptModel
    {
        public string Id { get; set; } = string.Empty;
        public string SupplierId { get; set; } = string.Empty;
        public DateTime ImportDate { get; set; } = DateTime.Now;
        public List<ImportItemModel> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(i => i.LineTotal);
    }

    public sealed class ServiceModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Group { get; set; } = "Khám bệnh";
        public int DurationMinutes { get; set; } = 30;
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class InvoiceItemModel
    {
        public string ItemName { get; set; } = string.Empty;
        public string ItemType { get; set; } = "Dịch vụ";
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }

    public sealed class InvoiceModel
    {
        public string Id { get; set; } = string.Empty;
        public string PetId { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public decimal DiscountPercent { get; set; }
        public string Status { get; set; } = "Chưa thanh toán";
        public List<InvoiceItemModel> Items { get; set; } = new();
        public decimal SubTotal => Items.Sum(i => i.LineTotal);
        public decimal FinalAmount => Math.Round(SubTotal * (1 - DiscountPercent / 100m), 0);
    }

    public sealed class PaymentModel
    {
        public string Id { get; set; } = string.Empty;
        public string InvoiceId { get; set; } = string.Empty;
        public DateTime PaidDate { get; set; } = DateTime.Now;
        public string Method { get; set; } = "Tiền mặt";
        public decimal AmountPaid { get; set; }
        public string ReferenceCode { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }

    public sealed class EmployeeModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Department { get; set; } = "Lễ tân & CSKH";
        public string Position { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime HireDate { get; set; } = DateTime.Today.AddYears(-1);
        public string Status { get; set; } = "Đang làm việc";
    }

    public sealed class DoctorModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = "Nội khoa thú y";
        public string LicenseNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string WorkDays { get; set; } = "T2, T3, T4, T5, T6";
        public int MonthlyCases { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public sealed class AccountModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = "123456";
        public string EmployeeId { get; set; } = string.Empty;
        public string Role { get; set; } = "Lễ tân";
        public bool IsActive { get; set; } = true;
        public List<string> Permissions { get; set; } = new();
    }

    /// <summary>
    /// Kho dữ liệu mẫu dùng chung cho toàn bộ các form khi chưa nối CSDL.
    /// </summary>
    public static class SampleDataStore
    {
        public static List<string> Doctors { get; } = new()
        {
            "BS. Trần Hoàng Nam",
            "BS. Lê Thị Thảo",
            "BS. Phạm Quốc Huy"
        };

        public static List<(string Name, string Unit, decimal Price, int Stock)> QuickMedicines { get; } = new()
        {
            ("Amoxicillin 250mg", "Viên", 8000m, 120),
            ("Men tiêu hóa Bio-Pet", "Gói", 15000m, 85),
            ("Kháng viêm Meloxicam 1.5mg", "Viên", 12000m, 64),
            ("Nhỏ tai Otibiotic", "Lọ", 95000m, 22),
            ("Vitamin tổng hợp Nutri-Plus", "Tuýp", 145000m, 18)
        };
        public static List<OwnerModel> Owners { get; } = new()
        {
            new OwnerModel { Id = "KH001", FullName = "Nguyễn Văn An", Phone = "0901234567", Email = "an.nguyen@gmail.com", Address = "123 Lê Lợi, Q.1, TP.HCM", CustomerGroup = "VIP", Note = "Khách hàng thân thiết từ 2023" },
            new OwnerModel { Id = "KH002", FullName = "Trần Thị Bình", Phone = "0912345678", Email = "binh.tran@gmail.com", Address = "45 Nguyễn Huệ, Q.1, TP.HCM", CustomerGroup = "Thường", Note = "Ưu tiên khám buổi sáng" },
            new OwnerModel { Id = "KH003", FullName = "Lê Hoàng Minh", Phone = "0987654321", Email = "minh.le@gmail.com", Address = "78 Cách Mạng Tháng 8, Q.3, TP.HCM", CustomerGroup = "VIP", Note = "Nuôi 2 bé chó" },
            new OwnerModel { Id = "KH004", FullName = "Phạm Ngọc Linh", Phone = "0934567890", Email = "linh.pham@gmail.com", Address = "210 Phan Xích Long, Phú Nhuận, TP.HCM", CustomerGroup = "Thường", Note = "" }
        };

        public static List<PetModel> Pets { get; } = new()
        {
            new PetModel { Id = "TC001", Name = "Milu", Species = "Chó", Breed = "Poodle", Gender = "Đực", BirthDate = new DateTime(2023, 5, 12), WeightKg = 6.2m, Microchip = "MC-900112", Allergies = "Dị ứng hải sản", OwnerId = "KH001", Status = "Đang theo dõi" },
            new PetModel { Id = "TC002", Name = "Milo", Species = "Mèo", Breed = "Mèo Ba Tư", Gender = "Đực", BirthDate = new DateTime(2024, 1, 20), WeightKg = 4.1m, Microchip = "MC-900145", Allergies = "Không", OwnerId = "KH002", Status = "Điều trị" },
            new PetModel { Id = "TC003", Name = "Luna", Species = "Chó", Breed = "Shih Tzu", Gender = "Cái", BirthDate = new DateTime(2022, 11, 3), WeightKg = 5.5m, Microchip = "MC-900188", Allergies = "Nhạy cảm kháng sinh Penicillin", OwnerId = "KH003", Status = "Đang theo dõi" },
            new PetModel { Id = "TC004", Name = "Charlie", Species = "Chó", Breed = "Labrador", Gender = "Đực", BirthDate = new DateTime(2021, 8, 15), WeightKg = 24.5m, Microchip = "MC-900201", Allergies = "Không", OwnerId = "KH003", Status = "Đang theo dõi" },
            new PetModel { Id = "TC005", Name = "Mimi", Species = "Mèo", Breed = "Anh lông ngắn", Gender = "Cái", BirthDate = new DateTime(2024, 6, 1), WeightKg = 3.4m, Microchip = "", Allergies = "Không", OwnerId = "KH004", Status = "Đang theo dõi" }
        };

        public static List<AppointmentModel> Appointments { get; } = new()
        {
            new AppointmentModel { Id = "LH001", PetId = "TC001", DoctorName = "BS. Trần Hoàng Nam", AppointmentTime = DateTime.Today.AddHours(8).AddMinutes(30), ServiceName = "Khám tổng quát", Status = "Hoàn thành", Note = "Tái khám định kỳ" },
            new AppointmentModel { Id = "LH002", PetId = "TC002", DoctorName = "BS. Lê Thị Thảo", AppointmentTime = DateTime.Today.AddHours(9).AddMinutes(15), ServiceName = "Khám da liễu", Status = "Đang khám", Note = "Ngứa vùng tai" },
            new AppointmentModel { Id = "LH003", PetId = "TC003", DoctorName = "BS. Trần Hoàng Nam", AppointmentTime = DateTime.Today.AddHours(10), ServiceName = "Tiêm phòng 7 bệnh", Status = "Chờ khám", Note = "" },
            new AppointmentModel { Id = "LH004", PetId = "TC004", DoctorName = "BS. Phạm Quốc Huy", AppointmentTime = DateTime.Today.AddHours(14), ServiceName = "Siêu âm tổng quát", Status = "Chờ khám", Note = "Nhịn ăn sáng" }
        };

        public static List<MedicalRecordModel> MedicalRecords { get; } = new()
        {
            new MedicalRecordModel
            {
                Id = "BA001", PetId = "TC001", DoctorName = "BS. Trần Hoàng Nam", ExamDate = DateTime.Today.AddDays(-12),
                WeightKg = 6.2m, TemperatureC = 38.4m, HeartRate = 96,
                Symptoms = "Biếng ăn nhẹ, phân hơi lỏng 2 ngày",
                Diagnosis = "Rối loạn tiêu hóa nhẹ",
                TreatmentPlan = "Bổ sung men tiêu hóa, theo dõi ăn uống 5 ngày",
                Services = "Khám tổng quát"
            },
            new MedicalRecordModel
            {
                Id = "BA002", PetId = "TC002", DoctorName = "BS. Lê Thị Thảo", ExamDate = DateTime.Today.AddDays(-2),
                WeightKg = 4.1m, TemperatureC = 38.7m, HeartRate = 110,
                Symptoms = "Gãi tai nhiều, có dịch nâu nhẹ ở ống tai",
                Diagnosis = "Viêm tai ngoài do nấm nhẹ",
                TreatmentPlan = "Vệ sinh tai hàng ngày, nhỏ thuốc Otibiotic 7 ngày",
                Services = "Khám da liễu, Soi kính hiển vi"
            }
        };

        public static List<VaccinationModel> Vaccinations { get; } = new()
        {
            new VaccinationModel { Id = "TP001", PetId = "TC001", VaccineName = "Rabies (Phòng dại)", DoseNumber = "Mũi nhắc năm", AdministeredDate = DateTime.Today.AddMonths(-2), NextReminderDate = DateTime.Today.AddMonths(10), DoctorName = "BS. Trần Hoàng Nam", Status = "Đã tiêm" },
            new VaccinationModel { Id = "TP002", PetId = "TC003", VaccineName = "Vaccine 7 bệnh (DHPP)", DoseNumber = "Mũi 3", AdministeredDate = DateTime.Today.AddMonths(-11), NextReminderDate = DateTime.Today.AddDays(12), DoctorName = "BS. Lê Thị Thảo", Status = "Sắp đến hạn" },
            new VaccinationModel { Id = "TP003", PetId = "TC004", VaccineName = "Bordetella (Ho cũi chó)", DoseNumber = "Mũi 1", AdministeredDate = DateTime.Today.AddYears(-1).AddDays(-10), NextReminderDate = DateTime.Today.AddDays(-10), DoctorName = "BS. Phạm Quốc Huy", Status = "Quá hạn" },
            new VaccinationModel { Id = "TP004", PetId = "TC005", VaccineName = "Vaccine 4 bệnh mèo", DoseNumber = "Mũi 2", AdministeredDate = DateTime.Today.AddDays(-5), NextReminderDate = DateTime.Today.AddDays(25), DoctorName = "BS. Lê Thị Thảo", Status = "Đã tiêm" }
        };

        public static List<PrescriptionModel> Prescriptions { get; } = new()
        {
            new PrescriptionModel
            {
                Id = "DT001", PetId = "TC001", RecordId = "BA001", DoctorName = "BS. Trần Hoàng Nam", CreatedDate = DateTime.Today.AddDays(-12),
                Items = new List<PrescriptionItemModel>
                {
                    new() { MedicineName = "Men tiêu hóa Bio-Pet", Unit = "Gói", Quantity = 10, Dosage = "1 gói x 2 lần/ngày sau ăn", Days = 5, UnitPrice = 15000m }
                }
            }
        };

        public static List<MedicineCategoryModel> MedicineCategories { get; } = new()
        {
            new MedicineCategoryModel { Id = "DM01", Name = "Kháng sinh", Description = "Thuốc điều trị nhiễm khuẩn đường hô hấp, tiêu hóa, da" },
            new MedicineCategoryModel { Id = "DM02", Name = "Vaccine", Description = "Vaccine phòng bệnh cho chó và mèo" },
            new MedicineCategoryModel { Id = "DM03", Name = "Tiêu hóa & Men", Description = "Men vi sinh, hỗ trợ tiêu hóa thú cưng" },
            new MedicineCategoryModel { Id = "DM04", Name = "Vitamin & Dinh dưỡng", Description = "Bổ sung khoáng chất, phục hồi thể trạng" },
            new MedicineCategoryModel { Id = "DM05", Name = "Da liễu & Nhỏ tai", Description = "Thuốc bôi ngoài da, nhỏ tai, trị nấm" }
        };

        public static List<SupplierModel> Suppliers { get; } = new()
        {
            new SupplierModel { Id = "NCC01", Name = "Công ty Dược Thú Y BioPharm", ContactPerson = "Nguyễn Quốc Việt", Phone = "02838112233", Email = "sales@biopharm.vn", Address = "KCN Tân Bình, TP.HCM", IsActive = true },
            new SupplierModel { Id = "NCC02", Name = "Pharmsource Vet Distribution", ContactPerson = "Trần Minh Tâm", Phone = "02839445566", Email = "order@pharmsource.vn", Address = "Quận 7, TP.HCM", IsActive = true },
            new SupplierModel { Id = "NCC03", Name = "Vemedim Animal Health", ContactPerson = "Lê Thị Hương", Phone = "02923889900", Email = "contact@vemedim.vn", Address = "Cần Thơ", IsActive = true }
        };

        public static List<MedicineModel> Medicines { get; } = new()
        {
            new MedicineModel { Id = "TH001", Name = "Amoxicillin 250mg", CategoryId = "DM01", Unit = "Viên", ImportPrice = 5000m, SellPrice = 8000m, StockQuantity = 120, MinStock = 30, Shelf = "Kệ A1", ExpiryDate = DateTime.Today.AddMonths(14) },
            new MedicineModel { Id = "TH002", Name = "Vaccine Dại (Rabies)", CategoryId = "DM02", Unit = "Liều", ImportPrice = 95000m, SellPrice = 150000m, StockQuantity = 8, MinStock = 15, Shelf = "Tủ lạnh 1", ExpiryDate = DateTime.Today.AddDays(22) },
            new MedicineModel { Id = "TH003", Name = "Men tiêu hóa Bio-Pet", CategoryId = "DM03", Unit = "Gói", ImportPrice = 9000m, SellPrice = 15000m, StockQuantity = 85, MinStock = 20, Shelf = "Kệ B2", ExpiryDate = DateTime.Today.AddMonths(10) },
            new MedicineModel { Id = "TH004", Name = "Nhỏ tai Otibiotic", CategoryId = "DM05", Unit = "Lọ", ImportPrice = 62000m, SellPrice = 95000m, StockQuantity = 6, MinStock = 10, Shelf = "Kệ C1", ExpiryDate = DateTime.Today.AddMonths(8) },
            new MedicineModel { Id = "TH005", Name = "Vitamin Nutri-Plus Gel", CategoryId = "DM04", Unit = "Tuýp", ImportPrice = 98000m, SellPrice = 145000m, StockQuantity = 0, MinStock = 8, Shelf = "Kệ B1", ExpiryDate = DateTime.Today.AddMonths(6) }
        };

        public static List<ImportReceiptModel> ImportReceipts { get; } = new();

        public static List<ServiceModel> Services { get; } = new()
        {
            new ServiceModel { Id = "DV001", Name = "Khám tổng quát", Group = "Khám bệnh", DurationMinutes = 30, Price = 150000m, IsActive = true },
            new ServiceModel { Id = "DV002", Name = "Khám da liễu & Soi nấm", Group = "Khám bệnh", DurationMinutes = 30, Price = 200000m, IsActive = true },
            new ServiceModel { Id = "DV003", Name = "Siêu âm ổ bụng", Group = "Cận lâm sàng", DurationMinutes = 25, Price = 350000m, IsActive = true },
            new ServiceModel { Id = "DV004", Name = "Xét nghiệm máu (CBC)", Group = "Cận lâm sàng", DurationMinutes = 20, Price = 280000m, IsActive = true },
            new ServiceModel { Id = "DV005", Name = "Tiêm phòng 7 bệnh", Group = "Tiêm phòng", DurationMinutes = 15, Price = 250000m, IsActive = true },
            new ServiceModel { Id = "DV006", Name = "Tắm & Cắt tỉa Spa", Group = "Chăm sóc", DurationMinutes = 60, Price = 320000m, IsActive = true }
        };

        public static List<InvoiceModel> Invoices { get; } = new()
        {
            new InvoiceModel
            {
                Id = "HD001", PetId = "TC001", CreatedDate = DateTime.Today.AddDays(-2), DiscountPercent = 10, Status = "Đã thanh toán",
                Items = new List<InvoiceItemModel>
                {
                    new() { ItemName = "Khám tổng quát", ItemType = "Dịch vụ", Quantity = 1, UnitPrice = 150000m },
                    new() { ItemName = "Men tiêu hóa Bio-Pet", ItemType = "Thuốc", Quantity = 10, UnitPrice = 15000m }
                }
            },
            new InvoiceModel
            {
                Id = "HD002", PetId = "TC002", CreatedDate = DateTime.Today, DiscountPercent = 0, Status = "Chưa thanh toán",
                Items = new List<InvoiceItemModel>
                {
                    new() { ItemName = "Khám da liễu & Soi nấm", ItemType = "Dịch vụ", Quantity = 1, UnitPrice = 200000m },
                    new() { ItemName = "Nhỏ tai Otibiotic", ItemType = "Thuốc", Quantity = 1, UnitPrice = 95000m }
                }
            }
        };

        public static List<PaymentModel> Payments { get; } = new()
        {
            new PaymentModel { Id = "TT001", InvoiceId = "HD001", PaidDate = DateTime.Today.AddDays(-2), Method = "Chuyển khoản", AmountPaid = 270000m, ReferenceCode = "VCB-991822", Note = "Thanh toán đủ" }
        };

        public static List<EmployeeModel> Employees { get; } = new()
        {
            new EmployeeModel { Id = "NV001", FullName = "Nguyễn Minh Anh", Department = "Ban Giám đốc", Position = "Quản lý phòng khám", Phone = "0901112233", HireDate = new DateTime(2022, 1, 10), Status = "Đang làm việc" },
            new EmployeeModel { Id = "NV002", FullName = "BS. Trần Hoàng Nam", Department = "Bác sĩ thú y", Position = "Bác sĩ trưởng", Phone = "0902223344", HireDate = new DateTime(2022, 6, 15), Status = "Đang làm việc" },
            new EmployeeModel { Id = "NV003", FullName = "BS. Lê Thị Thảo", Department = "Bác sĩ thú y", Position = "Bác sĩ điều trị", Phone = "0903334455", HireDate = new DateTime(2023, 3, 1), Status = "Đang làm việc" },
            new EmployeeModel { Id = "NV004", FullName = "Lê Thu Hà", Department = "Lễ tân & CSKH", Position = "Lễ tân", Phone = "0904445566", HireDate = new DateTime(2024, 2, 12), Status = "Đang làm việc" },
            new EmployeeModel { Id = "NV005", FullName = "Phạm Văn Đức", Department = "Dược & Kho", Position = "Thủ kho thuốc", Phone = "0905556677", HireDate = new DateTime(2023, 9, 20), Status = "Đang làm việc" }
        };

        public static List<DoctorModel> DoctorProfiles { get; } = new()
        {
            new DoctorModel { Id = "BS001", FullName = "BS. Trần Hoàng Nam", Specialty = "Nội khoa & Tiêm phòng", LicenseNumber = "CCHN-TY-1024", Phone = "0902223344", WorkDays = "T2, T3, T4, T5, T6", MonthlyCases = 68, IsActive = true },
            new DoctorModel { Id = "BS002", FullName = "BS. Lê Thị Thảo", Specialty = "Da liễu & Ngoại khoa", LicenseNumber = "CCHN-TY-1189", Phone = "0903334455", WorkDays = "T2, T4, T6, T7", MonthlyCases = 54, IsActive = true },
            new DoctorModel { Id = "BS003", FullName = "BS. Phạm Quốc Huy", Specialty = "Chẩn đoán hình ảnh", LicenseNumber = "CCHN-TY-1305", Phone = "0906667788", WorkDays = "T3, T5, T7, CN", MonthlyCases = 41, IsActive = true }
        };

        public static List<AccountModel> Accounts { get; } = new()
        {
            new AccountModel { Username = "admin", EmployeeId = "NV001", Role = "Quản trị viên", IsActive = true, Permissions = new List<string> { "Hệ thống", "Khách hàng & Thú cưng", "Khám chữa bệnh", "Thuốc & Kho", "Tài chính", "Quản trị & Báo cáo" } },
            new AccountModel { Username = "bacsi", EmployeeId = "NV002", Role = "Bác sĩ thú y", IsActive = true, Permissions = new List<string> { "Khách hàng & Thú cưng", "Khám chữa bệnh" } },
            new AccountModel { Username = "letan", EmployeeId = "NV004", Role = "Lễ tân", IsActive = true, Permissions = new List<string> { "Khách hàng & Thú cưng", "Tài chính" } }
        };

        public static string GetOwnerName(string ownerId) =>
            Owners.FirstOrDefault(o => o.Id == ownerId)?.FullName ?? "Chưa xác định";

        public static int GetPetCountByOwner(string ownerId) =>
            Pets.Count(p => p.OwnerId == ownerId);

        public static string GenerateNextOwnerId() =>
            $"KH{Owners.Count + 1:D3}";

        public static string GenerateNextPetId() =>
            $"TC{Pets.Count + 1:D3}";

        public static string GetPetName(string petId) =>
            Pets.FirstOrDefault(p => p.Id == petId)?.Name ?? "Chưa xác định";

        public static string GenerateNextAppointmentId() => $"LH{Appointments.Count + 1:D3}";
        public static string GenerateNextRecordId() => $"BA{MedicalRecords.Count + 1:D3}";
        public static string GenerateNextVaccinationId() => $"TP{Vaccinations.Count + 1:D3}";
        public static string GenerateNextPrescriptionId() => $"DT{Prescriptions.Count + 1:D3}";
        public static string GenerateNextCategoryId() => $"DM{MedicineCategories.Count + 1:D2}";
        public static string GenerateNextSupplierId() => $"NCC{Suppliers.Count + 1:D2}";
        public static string GenerateNextMedicineId() => $"TH{Medicines.Count + 1:D3}";
        public static string GenerateNextImportId() => $"PN{ImportReceipts.Count + 1:D3}";
        public static string GetCategoryName(string catId) =>
            MedicineCategories.FirstOrDefault(c => c.Id == catId)?.Name ?? "Chưa phân loại";
        public static string GenerateNextServiceId() => $"DV{Services.Count + 1:D3}";
        public static string GenerateNextInvoiceId() => $"HD{Invoices.Count + 1:D3}";
        public static string GenerateNextPaymentId() => $"TT{Payments.Count + 1:D3}";
        public static string GenerateNextEmployeeId() => $"NV{Employees.Count + 1:D3}";
        public static string GenerateNextDoctorId() => $"BS{DoctorProfiles.Count + 1:D3}";
        public static string GetEmployeeName(string empId) =>
            Employees.FirstOrDefault(e => e.Id == empId)?.FullName ?? "Chưa xác định";
    }
}
