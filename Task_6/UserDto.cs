namespace ru.itis.shop.user.dto;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string ProfileDescription { get; set; }

    public UserDto(int id, string name, string email, string profileDescription)
    {
        Id = id;
        Name = name;
        Email = email;
        ProfileDescription = profileDescription;
    }

    public override string ToString()
    {
        return $"UserDto{{id={Id}, name='{Name}', email='{Email}', profileDescription='{ProfileDescription}'}}";
    }
}