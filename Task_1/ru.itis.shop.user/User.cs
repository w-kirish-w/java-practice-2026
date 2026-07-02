namespace Practice;

public class User
{
    private string _id;
    private string _email;
    private string _password;
    private string _profileDescription;
    public string Id;

    public User(string id, string email, string password, string profileDescription)
    {
        _id = id;
        _email = email;
        _password = password;
        _profileDescription = profileDescription;
    }

    public User(string email, string password, string profileDescription)
    {
        _email = email;
        _password = password;
        _profileDescription = profileDescription;
    }

    public string GetId()
    {
        return _id;
    }

    public void SetId(string id)
    {
        _id = id;
    }

    public string GetEmail()
    {
        return _email;
    }

    public void SetEmail(string email)
    {
        _email = email;
    }

    public string GetPassword()
    {
        return _password;
    }

    public void SetPassword(string password)
    {
        _password = password;
    }

    public string GetProfileDescription()
    {
        return _profileDescription;
    }

    public void SetProfileDescription(string profileDescription)
    {
        _profileDescription = profileDescription;
    }
}
