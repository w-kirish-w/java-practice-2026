using System;
using System.IO;
using Microsoft.Extensions.Configuration;
namespace Practice7.Util;

public class PropertiesReader
{
    private readonly string _fileName;
    private IConfiguration _configuration;

    public PropertiesReader(string fileName)
    {
        _fileName = fileName;
    }

    public IConfiguration LoadProperties()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(_fileName, optional: false, reloadOnChange: true);

        _configuration = builder.Build();
        
        Console.WriteLine(_configuration["Db:Url"]);
        Console.WriteLine(_configuration["Db:User"]);
        Console.WriteLine(_configuration["Db:Password"]);

        return _configuration;
    }

    public string GetProperty(string key)
    {
        return _configuration?[key];
    }
}