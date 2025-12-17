using System.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SchoolApp.Entities;

public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(query, connection);

        if (parameters != null)
            command.Parameters.AddRange(parameters);

        connection.Open();
        return command.ExecuteNonQuery();
    }

    public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(query, connection);

        if (parameters != null)
            command.Parameters.AddRange(parameters);

        using SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataTable table = new DataTable();
        adapter.Fill(table);

        return table;
    }

    public object ExecuteScalar(string query, SqlParameter[] parameters = null)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(query, connection);

        if (parameters != null)
            command.Parameters.AddRange(parameters);

        connection.Open();
        return command.ExecuteScalar();
    }
}
