using Microsoft.Data.Sqlite;
using PetHealthManagement.Models;

namespace PetHealthManagement.Data;

public sealed class PetListRow
{
    public PetModel Pet { get; init; } = new();
    public string OwnerName { get; init; } = string.Empty;
}

public sealed class PetRepository
{
    public IReadOnlyList<PetListRow> Search(string? keyword = null, string? species = null)
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT p.Id, p.Name, p.Species, p.Breed, p.Gender, p.BirthDate, p.WeightKg,
       p.Microchip, p.Allergies, p.OwnerId, p.Status, COALESCE(o.FullName, '')
FROM Pets p
LEFT JOIN Owners o ON o.Id = p.OwnerId
WHERE (@Keyword = '' OR p.Id LIKE @LikeKeyword OR p.Name LIKE @LikeKeyword OR p.Breed LIKE @LikeKeyword OR o.FullName LIKE @LikeKeyword)
  AND (@Species = '' OR p.Species = @Species)
ORDER BY p.Name COLLATE NOCASE;";
        string value = keyword?.Trim() ?? string.Empty;
        command.Parameters.AddWithValue("@Keyword", value);
        command.Parameters.AddWithValue("@LikeKeyword", $"%{value}%");
        command.Parameters.AddWithValue("@Species", species is "Tất cả loài" ? string.Empty : species?.Trim() ?? string.Empty);

        var result = new List<PetListRow>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new PetListRow
            {
                Pet = MapPet(reader),
                OwnerName = reader.IsDBNull(11) ? string.Empty : reader.GetString(11)
            });
        }

        return result;
    }

    public IReadOnlyList<PetModel> GetAll()
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Name, Species, Breed, Gender, BirthDate, WeightKg,
Microchip, Allergies, OwnerId, Status FROM Pets ORDER BY Name COLLATE NOCASE;";

        var result = new List<PetModel>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(MapPet(reader));
        return result;
    }

    public PetModel? GetById(string id)
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Name, Species, Breed, Gender, BirthDate, WeightKg,
Microchip, Allergies, OwnerId, Status FROM Pets WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapPet(reader) : null;
    }

    public string? GetFirstId()
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id FROM Pets ORDER BY Name COLLATE NOCASE LIMIT 1;";
        return command.ExecuteScalar() as string;
    }

    public string GenerateNextId()
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id FROM Pets WHERE Id LIKE 'TC%';";
        int max = 0;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            string id = reader.GetString(0);
            if (id.Length > 2 && int.TryParse(id[2..], out int number)) max = Math.Max(max, number);
        }

        return $"TC{max + 1:D3}";
    }

    public void Upsert(PetModel pet)
    {
        if (string.IsNullOrWhiteSpace(pet.Id)) throw new InvalidOperationException("Mã thú cưng không được để trống.");
        if (string.IsNullOrWhiteSpace(pet.Name)) throw new InvalidOperationException("Tên thú cưng không được để trống.");
        if (string.IsNullOrWhiteSpace(pet.OwnerId) || !OwnerExists(pet.OwnerId))
            throw new InvalidOperationException("Chủ nuôi không tồn tại.");
        if (pet.WeightKg < 0) throw new InvalidOperationException("Cân nặng không được âm.");
        if (HasMicrochip(pet.Microchip, pet.Id))
            throw new InvalidOperationException("Microchip đã được sử dụng cho thú cưng khác.");

        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO Pets (Id, Name, Species, Breed, Gender, BirthDate, WeightKg, Microchip, Allergies, OwnerId, Status)
VALUES (@Id, @Name, @Species, @Breed, @Gender, @BirthDate, @WeightKg, @Microchip, @Allergies, @OwnerId, @Status)
ON CONFLICT(Id) DO UPDATE SET
    Name = excluded.Name,
    Species = excluded.Species,
    Breed = excluded.Breed,
    Gender = excluded.Gender,
    BirthDate = excluded.BirthDate,
    WeightKg = excluded.WeightKg,
    Microchip = excluded.Microchip,
    Allergies = excluded.Allergies,
    OwnerId = excluded.OwnerId,
    Status = excluded.Status;";
        command.Parameters.AddWithValue("@Id", pet.Id);
        command.Parameters.AddWithValue("@Name", pet.Name.Trim());
        command.Parameters.AddWithValue("@Species", pet.Species.Trim());
        command.Parameters.AddWithValue("@Breed", pet.Breed.Trim());
        command.Parameters.AddWithValue("@Gender", pet.Gender.Trim());
        command.Parameters.AddWithValue("@BirthDate", pet.BirthDate.ToString("O"));
        command.Parameters.AddWithValue("@WeightKg", (double)pet.WeightKg);
        command.Parameters.AddWithValue("@Microchip", string.IsNullOrWhiteSpace(pet.Microchip) ? DBNull.Value : pet.Microchip.Trim());
        command.Parameters.AddWithValue("@Allergies", pet.Allergies.Trim());
        command.Parameters.AddWithValue("@OwnerId", pet.OwnerId.Trim());
        command.Parameters.AddWithValue("@Status", pet.Status.Trim());
        command.ExecuteNonQuery();
    }

    public void Delete(string id)
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Pets WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException("Không thể xóa thú cưng vì đã có lịch hẹn, bệnh án, tiêm chủng, đơn thuốc hoặc hóa đơn liên quan.", ex);
        }
    }

    private bool OwnerExists(string ownerId)
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Owners WHERE Id = @Id);";
        command.Parameters.AddWithValue("@Id", ownerId);
        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    private bool HasMicrochip(string microchip, string currentId)
    {
        if (string.IsNullOrWhiteSpace(microchip)) return false;
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Pets WHERE Microchip = @Microchip AND Id <> @Id);";
        command.Parameters.AddWithValue("@Microchip", microchip.Trim());
        command.Parameters.AddWithValue("@Id", currentId);
        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    private static PetModel MapPet(SqliteDataReader reader) => new()
    {
        Id = reader.GetString(0),
        Name = reader.GetString(1),
        Species = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
        Breed = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
        Gender = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
        BirthDate = ParseDate(reader.IsDBNull(5) ? string.Empty : reader.GetString(5)),
        WeightKg = reader.IsDBNull(6) ? 0 : (decimal)reader.GetDouble(6),
        Microchip = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
        Allergies = reader.IsDBNull(8) ? string.Empty : reader.GetString(8),
        OwnerId = reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
        Status = reader.IsDBNull(10) ? string.Empty : reader.GetString(10)
    };

    private static DateTime ParseDate(string value) =>
        DateTime.TryParse(value, null, System.Globalization.DateTimeStyles.RoundtripKind, out var date)
            ? date
            : DateTime.Today;
}
