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
                    "Server=.\\SQLEXPRESS;Database=LoginDb;Trusted_Connection=True;TrustServerCertificate=True");
            }

            // Tablo
            public DbSet<User> Users { get; set; }
            public DbSet<Register> registers { get; set; }
        

    }
}
