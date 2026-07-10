using ru.itis.shop.user.application;
using ru.itis.shop.user.domain;
using ru.itis.shop.user.dto;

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
            case "6":
                FindByProfileDescription();
                break;
            case "0":
                Environment.Exit(0);
                break;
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

    private static void PrintUserMenu()
    {
        Console.WriteLine("1. Регистрация пользователя");
        Console.WriteLine("2. Вход в систему");
        Console.WriteLine("3. Найти пользователя по id");
        Console.WriteLine("4. Обновить данные пользователя");
        Console.WriteLine("5. Показать всех пользователей");
        Console.WriteLine("6. Показать информацию о пользователях с заданным profileDescription");
        Console.WriteLine("0. Выход");
    }

    private void SignUp()
    {
        Console.WriteLine("Сейчас будем регистрировать пользователя");
        Console.WriteLine("Введите name:");
        string name = Console.ReadLine();
        Console.WriteLine("Введите email:");
        string email = Console.ReadLine();
        Console.WriteLine("Введите password:");
        string password = Console.ReadLine();
        Console.WriteLine("Введите описание профиля:");
        string profileDescription = Console.ReadLine();

        _userService.SignUp(name, email, password, profileDescription);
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
        Console.WriteLine("Введите ID пользователя:");
        string input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("ID не может быть пустым!");
            return;
        }
        if (int.TryParse(input, out int id))
        {
            try
            {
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
        else
        {
            Console.WriteLine("Некорректный ID");
        }
    }

    private void ShowAllUsers()
    {
        Console.WriteLine("Все пользователи");
        
        List<UserDto> users = _userService.FindAllUsers();
        
        if (users.Count == 0)
        {
            Console.WriteLine("Пользователи не найдены.");
            return;
        }

        Console.WriteLine($"Найдено пользователей: {users.Count}");
        
        foreach (UserDto user in users)
        {
            Console.WriteLine($"ID: {user.Id}");
            Console.WriteLine($"Имя: {user.Name}");
            Console.WriteLine($"Email: {user.Email}");
            Console.WriteLine($"Описание: {user.ProfileDescription}");
        }
    }
    
    private void FindByProfileDescription()
    {
        Console.WriteLine("Поиск пользователей по описанию профиля");
        Console.WriteLine("Введите описание профиля:");
        string profileDescription = Console.ReadLine();

        if (string.IsNullOrEmpty(profileDescription))
        {
            Console.WriteLine("Описание профиля не может быть пустым!");
            return;
        }

        try
        {
            List<UserDto> users = _userService.FindAllByProfileDescription(profileDescription);
            
            if (users.Count == 0)
            {
                Console.WriteLine($"Пользователи с описанием '{profileDescription}' не найдены.");
                return;
            }

            Console.WriteLine($"Найдено пользователей: {users.Count}");
            
            foreach (UserDto user in users)
            {
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"Имя: {user.Name}");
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