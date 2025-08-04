using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting; // ✅ Tambahkan ini
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllersWithViews();
        services.AddScoped<DapperContext>();
        services.AddScoped<BookRepository>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, DapperContext dbContext)
    {
        try
        {
            using var conn = dbContext.CreateConnection();
            conn.Open(); // tes koneksi
            Console.WriteLine("✅ Koneksi ke database berhasil!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Gagal koneksi ke database: " + ex.Message);
            throw; // biar langsung kelihatan error-nya
        }

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Book}/{action=Index}/{id?}");
            endpoints.MapControllers(); // untuk Web API
        });
    }

}
