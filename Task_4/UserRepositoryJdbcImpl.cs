using ru.itis.shop.user.domain;
using ru.itis.shop.user.repository;
using Npgsql;
using System;
using System.Collections.Generic;

namespace ru.itis.shop.user.infrastructure.persistence;

public class UserRepositoryJdbcImpl : IUserRepository
{
    private readonly string _connectionString;

    public UserRepositoryJdbcImpl(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    public List<User> FindAll()
    {
        List<User> users = new List<User>();
        
        try
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                
                string sql = "SELECT * FROM account";
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            User user = new User(
                                reader.GetInt32(0).ToString(),  // id → string
                                reader.GetString(1),            // first_name
                                reader.GetString(2),            // last_name
                                reader.GetInt32(3).ToString()   // age → string (для совместимости)
                            );
                            users.Add(user);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении пользователей: {ex.Message}");
            throw new InvalidOperationException("Ошибка при получении списка пользователей", ex);
        }

        return users;
    }
    
    public void Save(User user)
    {
        throw new NotImplementedException("Save() не реализован в JDBC репозитории");
    }

    public User? FindByEmail(string email)
    {
        throw new NotImplementedException("FindByEmail() не реализован в JDBC репозитории");
    }

    public User? FindById(string id)
    {
        throw new NotImplementedException("FindById() не реализован в JDBC репозитории");
    }

    public void Update(User user)
    {
        throw new NotImplementedException("Update() не реализован в JDBC репозитории");
    }
}