using ru.itis.shop.infrastructure.persistence.jdbc;
using ru.itis.shop.user.domain;
using ru.itis.shop.user.repository;
using Npgsql;
using System;
using System.Collections.Generic;

namespace ru.itis.shop.user.infrastructure.persistence.jdbc;

public class UserRepositoryJdbcImpl : IUserRepository
{
    private readonly string _fileName;
    private readonly UserMapper _userMapper;
    private readonly DriverManagerDataSource _dataSource;

    private readonly IRowMapper<User> _userRowMapper;

    public UserRepositoryJdbcImpl(DriverManagerDataSource dataSource)
    {
        _dataSource = dataSource;
        
        _userRowMapper = new RowMapper<User>((row) => new User(
            row.GetInt32(row.GetOrdinal("id")),
            row.GetString(row.GetOrdinal("name")),
            row.GetString(row.GetOrdinal("email")),
            row.GetString(row.GetOrdinal("password")),
            row.GetString(row.GetOrdinal("profileDescription"))
        ));
    }

    public void Save(User user)
    {
        // Заглушка
    }

    public User? FindByEmail(string email)
    {
        return null;
    }

    public User? FindById(int id)
    {
        return null;
    }

    public List<User> FindAll()
    {
        List<User> users = new List<User>();
        
        try
        {
            using (NpgsqlConnection connection = _dataSource.GetConnection())
            {
                using (NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM account", connection))
                {
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(_userRowMapper.MapRow(reader));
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
    
    public List<User> FindAllByProfileDescription(string profileDescription)
    {
        List<User> users = new List<User>();
        
        try
        {
            using (NpgsqlConnection connection = _dataSource.GetConnection())
            {
                string sql = "SELECT * FROM account WHERE profileDescription = @profileDescription";
                
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@profileDescription", profileDescription);
                    
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(_userRowMapper.MapRow(reader));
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

    public void Update(User user)
    {
        try
        {
            if (!File.Exists(_fileName))
            {
                throw new InvalidOperationException("Файл с пользователями не найден");
            }
            
            List<string> lines = new List<string>(File.ReadAllLines(_fileName));
            bool userFound = false;

            for (int i = 0; i < lines.Count; i++)
            {
                User? existingUser = _userMapper.FromLine(lines[i]);
                if (existingUser != null && existingUser.Id == user.Id)
                {
                    lines[i] = _userMapper.ToLine(user);
                    userFound = true;
                    break;
                }
            }

            if (!userFound)
            {
                throw new InvalidOperationException($"Пользователь с ID {user.Id} не найден");
            }

            File.WriteAllLines(_fileName, lines);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException("Ошибка при обновлении пользователя", ex);
        }
    }
}