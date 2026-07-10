using ru.itis.shop.user.domain;

namespace ru.itis.shop.user.infrastructure.persistence;

public class UserMapper
{
    public User FromLine(string line)
    {
        string[] parts = line.Split('|');
        return new User(int.Parse(parts[0]), parts[1], parts[2], parts[3], parts[4]);
    }

    public string ToLine(User user)
    {
        return user.Id + "|" + user.Name + "|" + user.Email + "|" + user.Password + "|" + user.ProfileDescription;
    }
}