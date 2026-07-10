using ru.itis.shop.infrastructure.persistence.jdbc;
using ru.itis.shop.user.api;
using ru.itis.shop.user.application;
using ru.itis.shop.user.infrastructure.persistence.jdbc;
using ru.itis.shop.user.repository;
using System;

namespace ru.itis.shop.app;

public class Program
{
    public static void Main(string[] args)
    {
        string connectionString = "Host=localhost;Port=5432;Database=shop_db;Username=postgres;Password=qwerty007;";
        var dataSource = new DriverManagerDataSource("jdbc:postgresql://localhost:5432/shop_db", "postgres", "12345678");

        UserRepositoryJdbcImpl userRepository = new UserRepositoryJdbcImpl(dataSource);
        
        var users = userRepository.FindAll();

        foreach (var user in users)
        {
            Console.WriteLine(user);
        }

        // UserService userService = new UserService(userRepository);
        // UserConsoleOperations operations = new UserConsoleOperations(userService);
        // 
        // while (true)
        // {
        //     operations.ShowMenu();
        // }
    }
}