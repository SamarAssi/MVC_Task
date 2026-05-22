using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MVC;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=MVC_Task;User Id=sa;Password=Samar@2452;TrustServerCertificate=True");
    }
}
