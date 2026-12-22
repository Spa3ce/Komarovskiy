using Komarovskiy.UI.TempModels;
using Microsoft.EntityFrameworkCore;

namespace Komarovskiy.UI.TempData
{
    public class AppDbContext : DbContext
    {
        // Основной конструктор (оставить)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Временный пустой конструктор (добавить по п. 3.3)
        public AppDbContext()
        {
        }

        // Временный OnConfiguring (добавить по п. 3.3)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite("");
        }

        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}