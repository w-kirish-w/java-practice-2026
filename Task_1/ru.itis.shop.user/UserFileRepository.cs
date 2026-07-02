namespace Practice;

public class UserFileRepository : IUserRepository
{
    private readonly string _fileName;

    public UserFileRepository(string fileName)
    {
        _fileName = fileName;
    }

    public void Save(User user)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(_fileName, true))
            {
                string id = Guid.NewGuid().ToString();
                user.Id = id;
                writer.WriteLine($"{user.GetId()}|{user.GetEmail()}|{user.GetPassword()}|{user.GetProfileDescription()}");
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Ошибка при сохранении пользователя", ex);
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
        return null;    1 
    }
}