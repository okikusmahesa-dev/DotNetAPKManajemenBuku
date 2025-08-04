using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;

namespace BookApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            // 🔍 Tes koneksi database sebelum menjalankan aplikasi
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    // Ambil konfigurasi dari DI container, bukan new ConfigurationBuilder lagi
                    var config = services.GetRequiredService<IConfiguration>();
                    var connStr = config.GetConnectionString("DefaultConnection");

                    Console.WriteLine("✅ Connection string loaded: " + connStr);

                    using var conn = new SqlConnection(connStr);
                    conn.Open();
                    Console.WriteLine("✅ Connected successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("🔥 Error saat koneksi DB: " + ex.Message);
                }
            }

            await host.RunAsync();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
