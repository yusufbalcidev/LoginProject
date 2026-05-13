using Login.app.Models;
using Microsoft.EntityFrameworkCore;

namespace Login.app.Context
{
    public class AppDbContext:DbContext
    {
        
            // Veritabanı bağlantısı
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(
                    "Server=DESKTOP-IOSDCH4\\MSSQL;Database=LoginDb;Trusted_Connection=True;TrustServerCertificate=True");
            }

            // Tablo
            public DbSet<User> Users { get; set; }
            public DbSet<Role> Roles { get; set; }
        

    }
}
