namespace Practice;

class Program
{
    static void Main(string[] args)
    {
        var userFileRepository = new UserFileRepository("user.txt");
        var userDatabaseRepository = new UserDatabaseRepository();
        var operations = new UserConsoleOperations(userFileRepository);

        while (true)
        {
            operations.ShowMenu();
        }
    }
}