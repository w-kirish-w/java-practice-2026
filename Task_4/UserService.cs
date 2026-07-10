using ru.itis.shop.user.domain;
using ru.itis.shop.user.repository;

namespace ru.itis.shop.user.application;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void SignUp(string email, string password, string profileDescription)
    {
        User user = new User(email, password, profileDescription);
        _userRepository.Save(user);
    }

    public bool SignIn(string email, string password)
    {
        User? user = _userRepository.FindByEmail(email);

        if (user != null)
        {
            return user.Password == password;
        }
        
        return false;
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
        
        _userRepository.Update(user);
        
        return true;
    }
    
    public User? FindUserById(string id)
    {
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException("ID не может быть пустым", nameof(id));

        return _userRepository.FindById(id);
    }
    public List<User> FindAllUsers()
    {
        return _userRepository.FindAll();
    }
}