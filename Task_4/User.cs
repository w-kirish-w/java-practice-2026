namespace ru.itis.shop.user.domain;

public class User
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string ProfileDescription { get; set; }

    public User(string id, string email, string password, string profileDescription)
    {
        Id = id;
        Email = email;
        Password = password;
        ProfileDescription = profileDescription;
    }

    public User(string email, string password, string profileDescription)
    {
        Email = email;
        Password = password;
        ProfileDescription = profileDescription;
    }
}