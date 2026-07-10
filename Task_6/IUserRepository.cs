using ru.itis.shop.user.domain;
using System.Collections.Generic;
using ru.itis.shop.user.dto;

namespace ru.itis.shop.user.repository;

public interface IUserRepository
{
    void Save(User user);
    User? FindByEmail(string email);
    User? FindById(int id);
    List<UserDto> FindAll();
    List<UserDto> FindAllByProfileDescription(string profileDescription);
    void UpdateProfileDescriptionByEmail(string email, string newDescription);
}