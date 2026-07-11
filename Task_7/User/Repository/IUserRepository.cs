using Practice7.User.Dto;

namespace Practice7.User.Repository;

public interface IUserRepository
{
    void Save(Domain.User user);
    Domain.User? FindByEmail(string email);
    Domain.User? FindById(int id);
    List<UserDto> FindAll();
    List<UserDto> FindAllByProfileDescription(string profileDescription);
    void UpdateProfileDescriptionByEmail(string email, string newDescription);
}