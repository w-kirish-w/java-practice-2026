namespace Practice;

public class UserDatabaseRepository : IUserRepository
{
    public void Save(User user)
    {
        Console.WriteLine("Сохраняем в базу данных...");
    }

    public User FindById(string id)
    {
        Console.WriteLine("Получаем из базы данных...");
        return null;
    }
}