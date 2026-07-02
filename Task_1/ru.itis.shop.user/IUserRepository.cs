namespace Practice;

public interface IUserRepository
{
    void Save(User user);
    User? FindById(string id);
}