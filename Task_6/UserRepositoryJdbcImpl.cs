using ru.itis.shop.infrastructure.persistence.jdbc;
using ru.itis.shop.user.domain;
using ru.itis.shop.user.repository;
using Npgsql;
using System;
using System.Collections.Generic;
using ru.itis.shop.user.dto;

namespace ru.itis.shop.user.infrastructure.persistence.jdbc;

public class UserRepositoryJdbcImpl : IUserRepository
{
    private readonly string _connectionString;

    public UserRepositoryJdbcImpl(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Save(User user)
    {
        try
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                string sql = "insert into account(name, email, password, profileDescription) values(@name, @email, @password, @profileDescription)";
                
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@name", user.Name);
                    command.Parameters.AddWithValue("@email", user.Email);
                    command.Parameters.AddWithValue("@password", user.Password);
                    command.Parameters.AddWithValue("@profileDescription", user.ProfileDescription);

                    int affectedRowsCount = command.ExecuteNonQuery();

                    if (affectedRowsCount != 1)
                    {
                        throw new Exception("Can't insert");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Ошибка при сохранении пользователя", ex);
        }
    }

    public User? FindByEmail(string email)
    {
        try
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                string sql = "select * from account where email = @email";
                
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@email", email);

                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                reader.GetString(4)
                            );
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ошибка при поиске пользователя по email '{email}'", ex);
        }
        
        return null;
    }

    public User? FindById(int id)
    {
        try
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                string sql = "select * from account where id = @id";
                
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                reader.GetString(4)
                            );
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ошибка при поиске пользователя с ID {id}", ex);
        }
        
        return null;
    }

    public List<UserDto> FindAll()
    {
        List<UserDto> users = new List<UserDto>();
        
        try
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                
                using (NpgsqlCommand command = new NpgsqlCommand("select id, name, email, profileDescription from account", connection))
                {
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UserDto(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3)
                            ));
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Ошибка при получении списка пользователей", ex);
        }
        
        return users;
    }
    
    public List<UserDto> FindAllByProfileDescription(string profileDescription)
    {
        List<UserDto> users = new List<UserDto>();
        
        try
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                string sql = "select id, name, email, profileDescription from account where profileDescription = @profileDescription";
                
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@profileDescription", profileDescription);

                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UserDto(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3)
                            ));
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ошибка при поиске пользователей с описанием '{profileDescription}'", ex);
        }
        
        return users;
    }

    public void UpdateProfileDescriptionByEmail(string email, string newDescription)
    {
        try
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                string sql = "update account set profileDescription = @profileDescription where email = @email";
                
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@profileDescription", newDescription);
                    command.Parameters.AddWithValue("@email", email);

                    int affectedRowsCount = command.ExecuteNonQuery();

                    if (affectedRowsCount != 1)
                    {
                        throw new Exception($"Пользователь с email '{email}' не найден");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ошибка при обновлении описания пользователя с email '{email}'", ex);
        }
    }
}