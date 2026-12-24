using System.Globalization;
using ApplicationLayer.Interfaces;
using Domain;
using Microsoft.Data.Sqlite;

namespace Data.Repositories;

public sealed class PeopleRepository : IAdd<PeopleEntity>, IUpdate<PeopleEntity>, IDelete<PeopleEntity>, IGet<PeopleEntity>
{
    private const string CreateTableSql = "CREATE TABLE IF NOT EXISTS People (Id TEXT NOT NULL PRIMARY KEY, Name TEXT NOT NULL, Birthdate TEXT NOT NULL);";
    private readonly string _connectionString;

    public PeopleRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task Add(PeopleEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await EnsureSchemaAsync(connection);

        await using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO People (Id, Name, Birthdate) VALUES ($id, $name, $birthdate);";
        command.Parameters.AddWithValue("$id", entity.Id.ToString("D"));
        command.Parameters.AddWithValue("$name", entity.Name);
        command.Parameters.AddWithValue("$birthdate", entity.Birthdate.ToString("O", CultureInfo.InvariantCulture));
        await command.ExecuteNonQueryAsync();
    }

    public async Task Update(PeopleEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await EnsureSchemaAsync(connection);

        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE People SET Name = $name, Birthdate = $birthdate WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", entity.Id.ToString("D"));
        command.Parameters.AddWithValue("$name", entity.Name);
        command.Parameters.AddWithValue("$birthdate", entity.Birthdate.ToString("O", CultureInfo.InvariantCulture));

        if (await command.ExecuteNonQueryAsync() == 0)
        {
            throw new KeyNotFoundException($"No person with ID '{entity.Id}' was found.");
        }
    }

    public async Task Delete(Guid id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await EnsureSchemaAsync(connection);

        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM People WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString("D"));

        if (await command.ExecuteNonQueryAsync() == 0)
        {
            throw new KeyNotFoundException($"No person with ID '{id}' was found.");
        }
    }

    public async Task<IEnumerable<PeopleEntity>> Get()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await EnsureSchemaAsync(connection);

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Birthdate FROM People ORDER BY Name;";

        var people = new List<PeopleEntity>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            people.Add(ReadPeople(reader));
        }

        return people;
    }

    public async Task<PeopleEntity?> GetById(Guid id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await EnsureSchemaAsync(connection);

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Birthdate FROM People WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString("D"));

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadPeople(reader) : null;
    }

    private static async Task EnsureSchemaAsync(SqliteConnection connection)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = CreateTableSql;
        await command.ExecuteNonQueryAsync();
    }

    private static PeopleEntity ReadPeople(SqliteDataReader reader)
    {
        var id = Guid.Parse(reader.GetString(0));
        var name = reader.GetString(1);
        var birthdate = DateTime.Parse(reader.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        return PeopleEntity.Rehydrate(id, name, birthdate);
    }
}
