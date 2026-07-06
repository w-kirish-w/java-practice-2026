using ru.itis.shop.user.api;
using ru.itis.shop.user.application;
using ru.itis.shop.user.infrastructure.persistence;

namespace ru.itis.shop.app;

class Program
{
    static void Main(string[] args)
    {
        UserFileRepository userFileRepository = new UserFileRepository("users.txt", new UserMapper());
        UserService userService = new UserService(userFileRepository);

        UserConsoleOperations operations = new UserConsoleOperations(userService);

        while (true)
        {
            operations.ShowMenu();
        }
    }
}