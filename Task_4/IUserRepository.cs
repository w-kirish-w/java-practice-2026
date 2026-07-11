using ru.itis.shop.user.domain;

namespace ru.itis.shop.user.repository;

public interface IUserRepository
{
    void Save(User user);
    User? FindByEmail(string email);
    User? FindById(string id);
    void Update(User user);
    List<User> FindAll();
}