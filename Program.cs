using System;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using user_management_app.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using user_management_app.Models;
using Microsoft.AspNetCore.Identity;

var runtimeVersion = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
Console.WriteLine($"Running on: {runtimeVersion}");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.WebHost.CaptureStartupErrors(true);
    builder.WebHost.UseSetting("detailedErrors", "true");

    builder.Services.AddRazorPages();
    builder.Services.AddHealthChecks();

    builder.Services.AddDbContext<UserIndexContext>((services, options) =>
 {
     var config = services.GetRequiredService<IConfiguration>();
     var env = services.GetRequiredService<IHostEnvironment>();
     var logger = services.GetRequiredService<ILogger<UserIndexContext>>();

     try
     {
         // Always use DefaultConnection for now (remove env.IsProduction check)
         var connectionString = config.GetConnectionString("DefaultConnection") ??
             throw new Exception("Missing connection string");

         // Always apply SSL configuration (Aiven requires it)
         var certBase64 = config["AIVEN_CA_CERT"] ??
                        throw new Exception("AIVEN_CA_CERT is required");

         var certPath = Path.Combine(Path.GetTempPath(), "aiven-ca.pem");
         File.WriteAllText(certPath, Encoding.UTF8.GetString(Convert.FromBase64String(certBase64)));

         var csb = new MySqlConnectionStringBuilder(connectionString)
         {
             SslMode = MySqlSslMode.VerifyCA,
             SslCa = certPath,
             TlsVersion = "TLSv1.2,TLSv1.3"
         };

         logger.LogInformation($"Using connection string: {csb.ConnectionString}");
         options.UseMySql(csb.ConnectionString, ServerVersion.AutoDetect(csb.ConnectionString));
     }
     catch (Exception ex)
     {
         logger.LogCritical(ex, "Database configuration failed");
         throw;
     }
 });
    builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
    builder.Services.AddSession();
    var app = builder.Build();

    // 4. Pre-startup checks
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        Console.WriteLine("Application successfully started");
    });

    // Configure pipeline
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseSession();
    app.UseAuthorization();
    app.MapRazorPages();
    app.MapHealthChecks("/health");

    // 5. Explicit startup message
    app.Logger.LogInformation("Starting application...");
    Console.WriteLine("Starting application...");

    app.Run();
}
catch (Exception ex)
{
    // 6. Global error handler with detailed logging
    Console.WriteLine($"Fatal startup error: {ex}");
    throw;
}