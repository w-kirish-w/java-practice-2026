using Npgsql;
using System;

namespace ru.itis.shop.infrastructure.persistence.jdbc;

public class DriverManagerDataSource
{
    private readonly string _dbUrl;
    private readonly string _dbUser;
    private readonly string _dbPassword;
    private NpgsqlConnection _connection;

    public DriverManagerDataSource(string dbUrl, string dbUser, string dbPassword)
    {
        _dbUrl = dbUrl;
        _dbUser = dbUser;
        _dbPassword = dbPassword;
    }

    public NpgsqlConnection GetConnection()
    {
        if (_connection == null || _connection.State != System.Data.ConnectionState.Open)
        {
            MakeConnection();
        }

        return _connection;
    }

    private void MakeConnection()
    {
        try
        {
            string connectionString = ConvertJdbcUrlToNpgsql(_dbUrl, _dbUser, _dbPassword);
            _connection = new NpgsqlConnection(connectionString);
            _connection.Open();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Ошибка подключения к базе данных", ex);
        }
    }

    private string ConvertJdbcUrlToNpgsql(string jdbcUrl, string user, string password)
    {
        string url = jdbcUrl.Replace("jdbc:postgresql://", "");
        string[] parts = url.Split('/');
        string hostPort = parts[0];
        string database = parts[1];
        
        string[] hostParts = hostPort.Split(':');
        string host = hostParts[0];
        string port = hostParts.Length > 1 ? hostParts[1] : "5432";

        return $"Host={host};Port={port};Database={database};Username={user};Password={password};";
    }
}