using ru.itis.shop.user.domain;
using ru.itis.shop.user.repository;
using System;
using System.IO;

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
                string id = Guid.NewGuid().ToString();
                user.Id = id;
                writer.WriteLine(_userMapper.ToLine(user));
            }
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException("Ошибка при сохранении пользователя", ex);
        }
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

    public User? FindById(string id)
    {
        if (!File.Exists(_fileName))
        {
            return null;
        }
        string[] lines = File.ReadAllLines(_fileName);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|'); 
            if (parts.Length == 4 && parts[0] == id) 
            { 
                return new User(parts[0], parts[1], parts[2], parts[3]);
            }
        }
        return null;
        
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
    
    public List<User> FindAll()
    {
        throw new NotImplementedException();
    }
}