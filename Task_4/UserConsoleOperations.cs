using ru.itis.shop.user.application;
using ru.itis.shop.user.domain;

namespace ru.itis.shop.user.api;

public class UserConsoleOperations
{
    private readonly UserService _userService;

    public UserConsoleOperations(UserService userService)
    {
        _userService = userService;
    }

    public void ShowMenu()
    {
        PrintUserMenu();

        string command = Console.ReadLine();

        switch (command)
        {
            case "1":
                SignUp();
                break;
            case "2":
                SignIn();
                break;
            case "3":
                FindUserById();
                break;
            case "4":
                UpdateUserProfile();
                break;
            case "5":
                ShowAllUsers();
                break;
            case "0":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Неизвестная команда!");
                break;
        }
    }

    private static void PrintUserMenu()
    {
        Console.WriteLine("1. Регистрация пользователя");
        Console.WriteLine("2. Вход в систему");
        Console.WriteLine("3. Найти пользователя по id");
        Console.WriteLine("4. Обновить данные пользователя");
        Console.WriteLine("5. Показать всех пользователей");
        Console.WriteLine("0. Выход");
    }

    private void SignUp()
    {
        Console.WriteLine("Сейчас будем регистрировать пользователя");
        Console.WriteLine("Введите email:");
        string email = Console.ReadLine();
        Console.WriteLine("Введите password:");
        string password = Console.ReadLine();
        Console.WriteLine("Введите описание профиля:");
        string profileDescription = Console.ReadLine();

        _userService.SignUp(email, password, profileDescription);
        Console.WriteLine("Пользователь зарегистрирован!");
    }

    private void SignIn()
    {
        Console.WriteLine("Вы можете войти в приложение");
        Console.WriteLine("Введите email:");
        string email = Console.ReadLine();
        Console.WriteLine("Введите password:");
        string password = Console.ReadLine();

        if (_userService.SignIn(email, password))
        {
            Console.WriteLine("Вы вошли в приложение");
        }
        else
        {
            Console.WriteLine("Email или пароль не верны");
        }
    }
    
    private void FindUserById()
    {
        try
        {
            Console.WriteLine("Введите ID пользователя:");
            string? id = Console.ReadLine();

            if (string.IsNullOrEmpty(id))
            {
                Console.WriteLine("ID не может быть пустым!");
                return;
            }

            User? user = _userService.FindUserById(id);

            if (user != null)
            {
                Console.WriteLine("Найден пользователь:");
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Описание профиля: {user.ProfileDescription}");
            }
            else
            {
                Console.WriteLine($"Пользователь с ID '{id}' не найден");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private void UpdateUserProfile()
    {
        try
        {
            Console.WriteLine("Введите email пользователя, данные которого хотите обновить:");
            string? email = Console.ReadLine();

            if (string.IsNullOrEmpty(email))
            {
                Console.WriteLine("Email не может быть пустым!");
                return;
            }

            Console.WriteLine("Введите новое описание профиля:");
            string? newProfileDescription = Console.ReadLine();

            if (string.IsNullOrEmpty(newProfileDescription))
            {
                Console.WriteLine("Описание профиля не может быть пустым!");
                return;
            }

            bool updated = _userService.UpdateProfile(email, newProfileDescription);

            if (updated)
            {
                Console.WriteLine($"Данные пользователя с email '{email}' успешно обновлены!");
            }
            else
            {
                Console.WriteLine($"Пользователь с email '{email}' не найден!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    
    private void ShowAllUsers()
    {
        try
        {
            Console.WriteLine("Все пользователи:");
            
            List<User> users = _userService.FindAllUsers();
            
            if (users.Count == 0)
            {
                Console.WriteLine("Пользователи не найдены.");
                return;
            }
            
            foreach (User user in users)
            {
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Описание: {user.ProfileDescription}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}