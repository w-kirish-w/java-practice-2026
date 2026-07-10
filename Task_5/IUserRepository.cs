using ru.itis.shop.user.domain;
using System.Collections.Generic;

namespace ru.itis.shop.user.repository;

public interface IUserRepository
{
    void Save(User user);
    User? FindByEmail(string email);
    User? FindById(int id);
    List<User> FindAll();
    List<User> FindAllByProfileDescription(string profileDescription);
    void Update(User user);
}