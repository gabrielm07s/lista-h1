using System.Data;
using Microsoft.Data.SqlClient;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories;

public class TeacherRepository : ITeacherRepository
{
    private const string Columns = "Id, [Name], Email, UrlLattes, DataAdmissao";
    private readonly string _connectionString;

    public TeacherRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public Teacher AddTeacher(Teacher teacher)
    {
        ArgumentNullException.ThrowIfNull(teacher);
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "INSERT INTO dbo.Teachers ([Name], Email, UrlLattes, DataAdmissao) OUTPUT INSERTED.Id VALUES (@Name, @Email, @UrlLattes, @DataAdmissao);",
            connection);
        AddTeacherParameters(command, teacher);
        connection.Open();
        teacher.Id = (int)command.ExecuteScalar()!;
        return teacher;
    }

    public bool UpdateTeacher(Teacher teacher)
    {
        ArgumentNullException.ThrowIfNull(teacher);
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "UPDATE dbo.Teachers SET [Name] = @Name, Email = @Email, UrlLattes = @UrlLattes, DataAdmissao = @DataAdmissao WHERE Id = @Id;",
            connection);
        AddTeacherParameters(command, teacher);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = teacher.Id;
        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public IReadOnlyList<Teacher> GetAllTeachers()
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand($"SELECT {Columns} FROM dbo.Teachers ORDER BY Id;", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var teachers = new List<Teacher>();
        while (reader.Read())
        {
            teachers.Add(MapTeacher(reader));
        }
        return teachers;
    }

    public Teacher? GetTeacherById(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand($"SELECT {Columns} FROM dbo.Teachers WHERE Id = @Id;", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapTeacher(reader) : null;
    }

    public bool DeleteTeacher(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("DELETE FROM dbo.Teachers WHERE Id = @Id;", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    private static void AddTeacherParameters(SqlCommand command, Teacher teacher)
    {
        ArgumentNullException.ThrowIfNull(teacher.Name);
        ArgumentNullException.ThrowIfNull(teacher.Email);
        ArgumentNullException.ThrowIfNull(teacher.UrlLattes);
        if (teacher.Name.Length > 200 || teacher.Email.Length > 320 || teacher.UrlLattes.Length > 500)
        {
            throw new ArgumentException("Name deve ter até 200 caracteres, Email até 320 e UrlLattes até 500.", nameof(teacher));
        }
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = teacher.Name;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 320).Value = teacher.Email;
        command.Parameters.Add("@UrlLattes", SqlDbType.NVarChar, 500).Value = teacher.UrlLattes;
        command.Parameters.Add("@DataAdmissao", SqlDbType.Date).Value = teacher.DataAdmissao.ToDateTime(TimeOnly.MinValue);
    }

    private static Teacher MapTeacher(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Email = reader.GetString(2),
        UrlLattes = reader.GetString(3),
        DataAdmissao = DateOnly.FromDateTime(reader.GetDateTime(4))
    };
}
