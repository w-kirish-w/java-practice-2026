using Practice7.User.Dto;
using Practice7.User.Domain;
using Practice7.User.Repository;

namespace Practice7.User.Application;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void SignUp(string name, string email, string password, string profileDescription)
    {
        Domain.User user = new Domain.User(name, email, password, profileDescription);
        _userRepository.Save(user);
    }

    public bool SignIn(string email, string password)
    {
        Domain.User? user = _userRepository.FindByEmail(email);

        if (user != null)
        {
            return user.Password == password;
        }
        else
        {
            return false;
        }
    }
    public List<UserDto> FindAllByProfileDescription(string profileDescription)
    {
        if (string.IsNullOrEmpty(profileDescription))
        {
            throw new ArgumentException("Описание профиля не может быть пустым", nameof(profileDescription));
        }

        return _userRepository.FindAllByProfileDescription(profileDescription);
    }

    public List<UserDto> FindAllUsers()
    {
        return _userRepository.FindAll();
    }

    public Domain.User? FindUserById(int id)
    {
        return _userRepository.FindById(id);
    }

    public bool UpdateProfile(string email, string newProfileDescription)
    {
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("Email не может быть пустым", nameof(email));
        }

        if (string.IsNullOrEmpty(newProfileDescription))
        {
            throw new ArgumentException("Описание профиля не может быть пустым", nameof(newProfileDescription));
        }

        Domain.User? user = _userRepository.FindByEmail(email);
        
        if (user == null)
        {
            return false;
        }

        user.ProfileDescription = newProfileDescription;
        
        _userRepository.UpdateProfileDescriptionByEmail(email, newProfileDescription);
        
        return true;
    }
}