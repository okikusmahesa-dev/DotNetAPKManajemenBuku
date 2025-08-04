using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;
using System;

public class DapperContext
{
    private readonly IConfiguration _config;
    private readonly string _connStr;

    public DapperContext(IConfiguration config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _connStr = _config.GetConnectionString("DefaultConnection");

        Console.WriteLine("🧪 DapperContext DIKONSTRUKSI");

        if (string.IsNullOrWhiteSpace(_connStr))
        {
            Console.WriteLine("❌ Connection string kosong/null.");
            throw new Exception("Connection string tidak ditemukan!");
        }

        Console.WriteLine("🔐 Connection String: " + _connStr);
    }

    public IDbConnection CreateConnection()
    {
        if (string.IsNullOrWhiteSpace(_connStr))
        {
            Console.WriteLine("❌ Connection string null saat CreateConnection.");
            throw new Exception("Connection string null.");
        }

        return new SqlConnection(_connStr);
    }
}
