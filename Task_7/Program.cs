using Practice7.Util;
using Microsoft.Extensions.Configuration;
using Practice7.User.Api;
using Practice7.User.Application;
using Practice7.User.Repository;
using ru.itis.shop.user.infrastructure.persistence.jdbc;

namespace Practice7;

class Program
{
    static void Main(string[] args)
    {
        var propertiesReader = new PropertiesReader("appsettings.json");

        IConfiguration properties = propertiesReader.LoadProperties();

        Console.WriteLine(properties["Db:Url"]);
        
        string connectionString = "Host=localhost;Port=5432;Database=shop_db;Username=postgres;Password=12345678;";
        
        IUserRepository userRepository = new UserRepositoryJdbcImpl(connectionString);
        UserService userService = new UserService(userRepository);
        UserConsoleOperations operations = new UserConsoleOperations(userService);
        
        while (true)
        { 
            operations.ShowMenu();
        }
    }
}