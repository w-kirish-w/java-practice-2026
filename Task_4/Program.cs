using ru.itis.shop.user.api;
using ru.itis.shop.user.application;
using ru.itis.shop.user.infrastructure.persistence;

namespace ru.itis.shop.app;

class Program
{
    private const string DbUrl = "Host=localhost;Port=5432;Database=java_2026;Username=postgres;Password=12345678";
    public static void Main(string[] args)
    {
        UserRepositoryJdbcImpl userRepository = new UserRepositoryJdbcImpl(DbUrl);
        UserService userService = new UserService(userRepository);
        UserConsoleOperations operations = new UserConsoleOperations(userService);

        while (true)
        {
            operations.ShowMenu();
        }
    }
}