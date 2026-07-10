using ru.itis.shop.user.domain;
using ru.itis.shop.user.repository;
using System;
using System.IO;
using ru.itis.shop.user.dto;

namespace ru.itis.shop.user.infrastructure.persistence;

public class UserFileRepository : IUserRepository
{
    private readonly string _fileName;
    private readonly UserMapper _userMapper;

    public UserFileRepository(string fileName, UserMapper userMapper)
    {
        _fileName = fileName;
        _userMapper = userMapper;
    }

    public void Save(User user)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(_fileName, true))
            {
                int newId = GetNextId();
                user.Id = newId;
                writer.WriteLine($"{user.Id}|{user.Name}|{user.Email}|{user.Password}|{user.ProfileDescription}");
            }
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException("Ошибка при сохранении пользователя", ex);
        }
    }

    private int GetNextId()
    {
        if (!File.Exists(_fileName)) return 1;
        
        string[] lines = File.ReadAllLines(_fileName);
        if (lines.Length == 0) return 1;
        
        string lastLine = lines[^1];
        string[] parts = lastLine.Split('|');
        if (parts.Length >= 1 && int.TryParse(parts[0], out int lastId))
        {
            return lastId + 1;
        }
        return 1;
    }

    public User? FindByEmail(string email)
    {
        try
        {
            if (!File.Exists(_fileName))
            {
                return null;
            }

            using (StreamReader reader = new StreamReader(_fileName))
            {
                string? line = reader.ReadLine();

                while (line != null)
                {
                    User? user = _userMapper.FromLine(line);
                    if (user != null && user.Email == email)
                    {
                        return user;
                    }

                    line = reader.ReadLine();
                }

                return null;
            }
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException("Ошибка при поиске пользователя по email", ex);
        }
    }

    public User? FindById(int id)
    {
        if (!File.Exists(_fileName))
        {
            return null;
        }
        string[] lines = File.ReadAllLines(_fileName);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|'); 
            if (parts.Length == 5 && int.TryParse(parts[0], out int userId) && userId == id) 
            { 
                return new User(userId, parts[1], parts[2], parts[3], parts[4]);
            }
        }
        return null;
    }

    public List<UserDto> FindAll()
    {
        List<UserDto> users = new List<UserDto>();

        try
        {
            if (!File.Exists(_fileName)) return users;

            string[] lines = File.ReadAllLines(_fileName);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 5)
                {
                    users.Add(new UserDto(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[4]));
                }
            }
        }
        catch (IOException ex)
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
            if (!File.Exists(_fileName)) return users;

            string[] lines = File.ReadAllLines(_fileName);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 5)
                {
                    var user = new UserDto(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[4]
                    );
                    
                    if (user.ProfileDescription == profileDescription)
                    {
                        users.Add(user);
                    }
                }
            }
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException($"Ошибка при поиске пользователей с описанием '{profileDescription}'", ex);
        }

        return users;
    }

    public void UpdateProfileDescriptionByEmail(string email, string newDescription)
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
                if (existingUser != null && existingUser.Email == email)
                {
                    existingUser.ProfileDescription = newDescription;
                    lines[i] = _userMapper.ToLine(existingUser);
                    userFound = true;
                    break;
                }
            }

            if (!userFound)
            {
                throw new InvalidOperationException($"Пользователь с email '{email}' не найден");
            }

            File.WriteAllLines(_fileName, lines);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException($"Ошибка при обновлении описания пользователя с email '{email}'", ex);
        }
    }
    
}