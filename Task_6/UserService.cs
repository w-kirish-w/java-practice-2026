using ru.itis.shop.user.domain;
using ru.itis.shop.user.dto;
using ru.itis.shop.user.repository;

namespace ru.itis.shop.user.application;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void SignUp(string name, string email, string password, string profileDescription)
    {
        User user = new User(name, email, password, profileDescription);
        _userRepository.Save(user);
    }

    public bool SignIn(string email, string password)
    {
        User? user = _userRepository.FindByEmail(email);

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

    public User? FindUserById(int id)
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

        User? user = _userRepository.FindByEmail(email);
        
        if (user == null)
        {
            return false;
        }

        user.ProfileDescription = newProfileDescription;
        
        _userRepository.UpdateProfileDescriptionByEmail(email, newProfileDescription);
        
        return true;
    }
}