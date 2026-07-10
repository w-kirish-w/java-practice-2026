using System;

namespace ru.itis.shop.user.domain;

public class User
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string ProfileDescription { get; set; }

    public User(int id, string name, string email, string password, string profileDescription)
    {
        Id = id;
        Name = name;
        Email = email;
        Password = password;
        ProfileDescription = profileDescription;
    }

    public User(string name, string email, string password, string profileDescription)
    {
        Name = name;
        Email = email;
        Password = password;
        ProfileDescription = profileDescription;
    }

    public override string ToString()
    {
        return $"User{{id={Id}, name='{Name}', email='{Email}', password='{Password}', profileDescription='{ProfileDescription}'}}";
    }
}