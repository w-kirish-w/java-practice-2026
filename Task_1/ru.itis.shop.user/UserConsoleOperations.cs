namespace Practice;

public class UserConsoleOperations
{
    private readonly IUserRepository _userRepository;

    public UserConsoleOperations(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void ShowMenu()
    {
        Console.WriteLine("1. Регистрация пользователя");
        Console.WriteLine("2. Вход в систему");
        Console.WriteLine("3. Найти пользователя по id");
        Console.WriteLine("0. Выход");

        string command = Console.ReadLine();

        switch (command)
        {
            case "1":
                Console.WriteLine("Сейчас будем регистрировать пользователя");
                Console.WriteLine("Введите email:");
                string email = Console.ReadLine();
                Console.WriteLine("Введите password:");
                string password = Console.ReadLine();
                Console.WriteLine("Введите описание профиля:");
                string profileDescription = Console.ReadLine();
                User user = new User(email, password, profileDescription);
                _userRepository.Save(user);
                break;
            case "2":
                Console.WriteLine("Вы можете войти в приложение");
                break;
            case "3":
                Console.WriteLine("Вошли по ID");
                break;
            case "0":
                Environment.Exit(0);
                break;
        }
    }
}