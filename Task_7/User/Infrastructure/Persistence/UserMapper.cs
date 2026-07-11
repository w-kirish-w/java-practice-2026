namespace Practice7.User.Infrastructure.Persistence;

public class UserMapper
{
    public Domain.User FromLine(string line)
    {
        string[] parts = line.Split('|');
        return new Domain.User(int.Parse(parts[0]), parts[1], parts[2], parts[3], parts[4]);
    }

    public string ToLine(Domain.User user)
    {
        return user.Id + "|" + user.Name + "|" + user.Email + "|" + user.Password + "|" + user.ProfileDescription;
    }
}