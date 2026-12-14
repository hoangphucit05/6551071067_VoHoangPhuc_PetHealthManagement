using Microsoft.Data.Sqlite;
using PetHealthManagement.Models;

namespace PetHealthManagement.Data;

public sealed class OwnerListRow
{
    public OwnerModel Owner { get; init; } = new();
    public int PetCount { get; init; }
}

public sealed class OwnerRepository
{
    public IReadOnlyList<OwnerListRow> Search(string? keyword = null, string? customerGroup = null)
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT o.Id, o.FullName, o.Phone, o.Email, o.Address, o.CustomerGroup, o.Note,
       COUNT(p.Id) AS PetCount
FROM Owners o
LEFT JOIN Pets p ON p.OwnerId = o.Id
WHERE (@Keyword = '' OR o.Id LIKE @LikeKeyword OR o.FullName LIKE @LikeKeyword OR o.Phone LIKE @LikeKeyword)
  AND (@Group = '' OR o.CustomerGroup = @Group)
GROUP BY o.Id, o.FullName, o.Phone, o.Email, o.Address, o.CustomerGroup, o.Note
ORDER BY o.FullName COLLATE NOCASE;";
        string value = keyword?.Trim() ?? string.Empty;
        command.Parameters.AddWithValue("@Keyword", value);
        command.Parameters.AddWithValue("@LikeKeyword", $"%{value}%");
        command.Parameters.AddWithValue("@Group", customerGroup is "Tất cả nhóm" ? string.Empty : customerGroup?.Trim() ?? string.Empty);

        var result = new List<OwnerListRow>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new OwnerListRow
            {
                Owner = MapOwner(reader),
                PetCount = reader.GetInt32(7)
            });
        }

        return result;
    }

    public IReadOnlyList<OwnerModel> GetAll()
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, FullName, Phone, Email, Address, CustomerGroup, Note
FROM Owners ORDER BY FullName COLLATE NOCASE;";

        var result = new List<OwnerModel>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(MapOwner(reader));
        return result;
    }

    public OwnerModel? GetById(string id)
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, FullName, Phone, Email, Address, CustomerGroup, Note
FROM Owners WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapOwner(reader) : null;
    }

    public string GenerateNextId()
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id FROM Owners WHERE Id LIKE 'KH%';";
        int max = 0;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            string id = reader.GetString(0);
            if (id.Length > 2 && int.TryParse(id[2..], out int number)) max = Math.Max(max, number);
        }

        return $"KH{max + 1:D3}";
    }

    public void Upsert(OwnerModel owner)
    {
        if (string.IsNullOrWhiteSpace(owner.Id)) throw new InvalidOperationException("Mã chủ nuôi không được để trống.");
        if (string.IsNullOrWhiteSpace(owner.FullName)) throw new InvalidOperationException("Họ và tên không được để trống.");
        if (string.IsNullOrWhiteSpace(owner.Phone) || owner.Phone.Any(c => !char.IsDigit(c)))
            throw new InvalidOperationException("Số điện thoại chỉ được chứa chữ số.");

        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO Owners (Id, FullName, Phone, Email, Address, CustomerGroup, Note)
VALUES (@Id, @FullName, @Phone, @Email, @Address, @CustomerGroup, @Note)
ON CONFLICT(Id) DO UPDATE SET
    FullName = excluded.FullName,
    Phone = excluded.Phone,
    Email = excluded.Email,
    Address = excluded.Address,
    CustomerGroup = excluded.CustomerGroup,
    Note = excluded.Note;";
        AddOwnerParameters(command, owner);
        command.ExecuteNonQuery();
    }

    public void Delete(string id)
    {
        using var connection = SqliteDb.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Owners WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException("Không thể xóa chủ nuôi vì vẫn còn thú cưng hoặc dữ liệu liên quan.", ex);
        }
    }

    private static void AddOwnerParameters(SqliteCommand command, OwnerModel owner)
    {
        command.Parameters.AddWithValue("@Id", owner.Id);
        command.Parameters.AddWithValue("@FullName", owner.FullName.Trim());
        command.Parameters.AddWithValue("@Phone", owner.Phone.Trim());
        command.Parameters.AddWithValue("@Email", owner.Email.Trim());
        command.Parameters.AddWithValue("@Address", owner.Address.Trim());
        command.Parameters.AddWithValue("@CustomerGroup", owner.CustomerGroup.Trim());
        command.Parameters.AddWithValue("@Note", owner.Note.Trim());
    }

    private static OwnerModel MapOwner(SqliteDataReader reader) => new()
    {
        Id = reader.GetString(0),
        FullName = reader.GetString(1),
        Phone = reader.GetString(2),
        Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
        Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
        CustomerGroup = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
        Note = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
    };
}
