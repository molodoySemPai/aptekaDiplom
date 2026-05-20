using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using aptekaDiplom.Models;
using System.IO;

namespace aptekaDiplom.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
        {
        }      
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CartItem>()
                .HasIndex(ci => new { ci.CartId, ci.MedicineId })
                .IsUnique();

            builder.Entity<Medicine>()
                .Property(m => m.Price)
                .HasPrecision(10, 2);

            builder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasPrecision(10, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.PriceAtTime)
                .HasPrecision(10, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.TotalPrice)
                .HasPrecision(10, 2);

            // Начальные данные (категории)
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Антибиотики", Description = "Препараты для борьбы с бактериальными инфекциями" },
                new Category { Id = 2, Name = "Обезболивающие", Description = "Препараты для снятия боли" },
                new Category { Id = 3, Name = "Витамины", Description = "Витаминные комплексы" }
            );

            // Начальные данные (препараты)
            builder.Entity<Medicine>().HasData(
                new Medicine { Id = 1, Name = "Амоксициллин", ActiveSubstance = "Амоксициллин", Description = "Антибиотик широкого спектра", Instructions = "Принимать по 1 таблетке 3 раза в день.", Price = 150m, StockQuantity = 100, CategoryId = 1, IsPrescriptionRequired = true, ImageUrl = "" },
                new Medicine { Id = 2, Name = "Нурофен", ActiveSubstance = "Ибупрофен", Description = "Обезболивающее и жаропонижающее средство.", Instructions = "Принимать при боли, по 1 таблетке.", Price = 200m, StockQuantity = 150, CategoryId = 2, IsPrescriptionRequired = false, ImageUrl = "" },
                new Medicine { Id = 3, Name = "Компливит", ActiveSubstance = "Мультивитамины", Description = "Витаминный комплекс.", Instructions = "По 1 таблетке в день после еды.", Price = 350m, StockQuantity = 80, CategoryId = 3, IsPrescriptionRequired = false, ImageUrl = "" }
            );
        }

        // Этот метод используется ТОЛЬКО при миграции
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Находим appsettings.json
                var currentDirectory = Directory.GetCurrentDirectory();
                var configPath = Path.Combine(currentDirectory, "appsettings.json");

                // Если файла нет, поднимаемся на уровень выше (для вложенных проектов)
                if (!File.Exists(configPath))
                {
                    configPath = Path.Combine(Directory.GetParent(currentDirectory).FullName, "appsettings.json");
                }

                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Path.GetDirectoryName(configPath))
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseNpgsql(connectionString);
            }
        }
    }

}