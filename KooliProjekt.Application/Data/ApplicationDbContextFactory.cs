using System;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KooliProjekt.Application.Data
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var candidates = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "KooliProjekt.WebAPI", "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "KooliProjekt.WebAPI", "appsettings.json"),
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "KooliProjekt.WebAPI", "appsettings.json"),
                @"C:\Users\Matu\source\repos\Programmeerimine2\KooliProjekt.WebAPI\appsettings.json"
            };

            string foundPath = null;
            foreach (var candidate in candidates)
            {
                var full = Path.GetFullPath(candidate);
                if (File.Exists(full))
                {
                    foundPath = full;
                    break;
                }
            }

            string connectionString = null;
            if (foundPath != null)
            {
                var json = File.ReadAllText(foundPath);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var csSection) &&
                    csSection.TryGetProperty("DefaultConnection", out var defConn))
                {
                    connectionString = defConn.GetString();
                }
            }

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = "Server=(localdb)\\mssqllocaldb;Database=aspnet-KooliProjekt-Gunnar;Trusted_Connection=True;MultipleActiveResultSets=true";
            }

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}